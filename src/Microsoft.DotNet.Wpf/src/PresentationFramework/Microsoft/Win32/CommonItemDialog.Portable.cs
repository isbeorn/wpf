// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

#if PORTABLE_WPF
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Input;
using System.Windows.Threading;
using MS.Internal.Portability.Windowing;

namespace Microsoft.Win32
{
    public abstract partial class CommonItemDialog
    {
        private bool _portableShowing;

        private protected abstract PortableFileDialogOptions CreatePortableOptions();

        private protected abstract void ValidatePortableSelection(PortableFileDialogResult selection, bool multiple);

        // Dialogs with a filter selection expose it here so a vetoed or failed item-ok handler can be rolled back.
        private protected virtual int PortableFilterIndex { get => 0; set { } }

        internal bool? ShowPortableDialog(Window owner)
        {
            if (_portableShowing) throw new InvalidOperationException("This file dialog is already showing.");
            if (!Environment.UserInteractive) throw new InvalidOperationException(SR.CantShowModalOnNonInteractive);
            owner ??= FindPortableOwner();
            owner.VerifyAccess();
            PortableFileDialogOptions options = CreatePortableOptions();
            _portableShowing = true;
            IPortableWindowPeer peer = null;
            bool pushed = false, failed = false;
            using var cancellation = new CancellationTokenSource();
            EventHandler cancel = (_, _) => cancellation.Cancel();
            owner.Closed += cancel;
            owner.Dispatcher.ShutdownStarted += cancel;
            ExceptionDispatchInfo cleanupFailure = null;
            IInputElement previousFocus = Keyboard.FocusedElement;
            try
            {
                peer = owner.PortableBeginFileDialog();
                if (peer is not IPortableFileDialogHost host)
                    throw new PlatformNotSupportedException("The native owner has no file chooser portal capability.");
                pushed = true;
                ComponentDispatcher.PushModal();
                while (true)
                {
                    cancellation.Token.ThrowIfCancellationRequested();
                    PortableFileDialogResult selection = AwaitPortableDialog(host.ShowFileDialogAsync(options, cancellation.Token), owner.Dispatcher);
                    if (!owner.PortableOwnsDialogPeer(peer) || !selection.Accepted) return false;
                    ValidatePortableSelection(selection, options.AllowMultiple);
                    string[] previousNames = MutableItemNames;
                    int previousFilter = PortableFilterIndex;
                    bool accepted = false;
                    try
                    {
                        MutableItemNames = selection.Paths.ToArray();
                        if (selection.FilterIndex is int selectedFilter) PortableFilterIndex = selectedFilter;
                        var args = new CancelEventArgs();
                        OnItemOk(args);
                        accepted = !args.Cancel;
                        if (accepted) return true;
                    }
                    finally
                    {
                        if (!accepted) { MutableItemNames = previousNames; PortableFilterIndex = previousFilter; }
                    }
                    if (!owner.PortableOwnsDialogPeer(peer)) return false;
                    options = CreatePortableOptions();
                }
            }
            catch (OperationCanceledException) when (cancellation.IsCancellationRequested) { return false; }
            catch { failed = true; throw; }
            finally
            {
                try { cancellation.Cancel(); }
                catch (Exception error) { cleanupFailure = ExceptionDispatchInfo.Capture(error); }
                owner.Closed -= cancel;
                owner.Dispatcher.ShutdownStarted -= cancel;
                if (pushed)
                    try { ComponentDispatcher.PopModal(); }
                    catch (Exception error) { cleanupFailure = ExceptionDispatchInfo.Capture(error); }
                if (peer != null)
                    try
                    {
                        owner.PortableEndFileDialog(peer, true);
                        if (owner.PortableOwnsDialogPeer(peer) && peer.IsEnabled && previousFocus is DependencyObject element &&
                            Window.GetWindow(element) == owner && !ReferenceEquals(Keyboard.FocusedElement, previousFocus))
                            Keyboard.Focus(previousFocus);
                    }
                    catch (Exception error) { cleanupFailure ??= ExceptionDispatchInfo.Capture(error); }
                _portableShowing = false;
                if (!failed) cleanupFailure?.Throw();
            }
        }

        private protected void ThrowIfPortableContextUnsupported()
        {
            if (ClientGuid != null || CustomPlaces?.Count > 0 || !string.IsNullOrEmpty(RootDirectory))
                throw new PlatformNotSupportedException("Windows shell places, root navigation and client persistence are unavailable in the native file chooser.");
        }

        private protected static void ValidatePortablePaths(PortableFileDialogResult selection, bool multiple)
        {
            if (selection.Paths.Count == 0 || (!multiple && selection.Paths.Count != 1) ||
                selection.Paths.Any(path => string.IsNullOrEmpty(path) || !Path.IsPathFullyQualified(path)))
                throw new InvalidDataException("The native file chooser returned an invalid local selection.");
        }

        private static Window FindPortableOwner()
        {
            Dispatcher dispatcher = Dispatcher.CurrentDispatcher;
            PresentationSource active = Keyboard.PrimaryDevice.ActiveSource;
            if (active != null && active.Dispatcher == dispatcher && !active.IsDisposed && active.RootVisual is Window focused && focused.IsVisible)
                return focused;
            foreach (PresentationSource source in PresentationSource.CurrentSources)
                if (source.Dispatcher == dispatcher && source.RootVisual is Window window && window.IsVisible && window.IsActive)
                    return window;
            Window main = Application.Current?.MainWindow;
            if (main != null && main.Dispatcher == dispatcher && main.IsVisible) return main;
            throw new PlatformNotSupportedException("A portable file dialog requires a visible native owner or active Window.");
        }

        private static PortableFileDialogResult AwaitPortableDialog(Task<PortableFileDialogResult> task, Dispatcher dispatcher)
        {
            var frame = new DispatcherFrame();
            _ = task.ContinueWith(_ => dispatcher.BeginInvoke(DispatcherPriority.Send, new Action(() => frame.Continue = false)),
                CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
            if (!task.IsCompleted) Dispatcher.PushFrame(frame);
            if (!task.IsCompleted) throw new InvalidOperationException("The dispatcher stopped before the native file chooser completed.");
            return task.GetAwaiter().GetResult();
        }
    }
}
#endif
