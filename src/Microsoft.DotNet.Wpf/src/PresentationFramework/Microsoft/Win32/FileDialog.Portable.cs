// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

#if PORTABLE_WPF
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Linq;
using MS.Internal.Portability.Windowing;

namespace Microsoft.Win32
{
    public abstract partial class FileDialog
    {
        private protected override int PortableFilterIndex
        {
            get => _filterIndex;
            set => _filterIndex = value;
        }

        private protected override PortableFileDialogOptions CreatePortableOptions()
        {
            bool save = this is SaveFileDialog;
            if (!save && this is not OpenFileDialog)
                throw new PlatformNotSupportedException("Only native OpenFileDialog and SaveFileDialog are supported.");
            ThrowIfPortableContextUnsupported();
            if (this is OpenFileDialog open && (open.ShowReadOnly || open.ReadOnlyChecked || open.ForcePreviewPane))
                throw new PlatformNotSupportedException("Windows read-only and preview controls are unavailable in the native file chooser.");
            if (this is SaveFileDialog saving && (saving.CreatePrompt || !saving.OverwritePrompt))
                throw new PlatformNotSupportedException("The native save chooser owns overwrite confirmation; CreatePrompt and disabling OverwritePrompt are unavailable.");
            var filters = new List<PortableFileDialogFilter>();
            if (!string.IsNullOrEmpty(Filter))
            {
                string[] parts = Filter.Split('|');
                for (int index = 0; index < parts.Length; index += 2)
                    filters.Add(new PortableFileDialogFilter(parts[index], Array.AsReadOnly(parts[index + 1].Split(';').Select(pattern => pattern == "*.*" ? "*" : pattern).ToArray())));
                if (_filterIndex < 1 || _filterIndex > filters.Count) throw new InvalidOperationException(SR.FileDialogInvalidFilterIndex);
            }
            string directory = InitialDirectory;
            if (string.IsNullOrEmpty(directory)) directory = Path.GetDirectoryName(FileName);
            if (string.IsNullOrEmpty(directory)) directory = DefaultDirectory;
            return new PortableFileDialogOptions(save ? PortableFileDialogKind.Save : PortableFileDialogKind.Open, Title, Path.GetFileName(FileName), directory,
                filters.AsReadOnly(), _filterIndex, this is OpenFileDialog selecting && selecting.Multiselect);
        }

        private protected override void ValidatePortableSelection(PortableFileDialogResult selection, bool multiple)
        {
            ValidatePortablePaths(selection, multiple);
            if (selection.FilterIndex is int index && (index < 1 || (!string.IsNullOrEmpty(Filter) && index > Filter.Split('|').Length / 2)))
                throw new InvalidDataException("The native file chooser returned an invalid filter index.");
        }
    }
}
#endif
