// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

#if PORTABLE_WPF
using System.IO;
using System.Linq;
using MS.Internal.Portability.Windowing;

namespace Microsoft.Win32
{
    public sealed partial class OpenFolderDialog
    {
        private protected override PortableFileDialogOptions CreatePortableOptions()
        {
            ThrowIfPortableContextUnsupported();
            string directory = InitialDirectory;
            if (string.IsNullOrEmpty(directory))
            {
                string name = FolderName;
                if (!string.IsNullOrEmpty(name)) directory = Directory.Exists(name) ? name : Path.GetDirectoryName(name);
            }
            if (string.IsNullOrEmpty(directory)) directory = DefaultDirectory;
            return new PortableFileDialogOptions(PortableFileDialogKind.Folder, Title, null, directory,
                Array.Empty<PortableFileDialogFilter>(), 0, Multiselect);
        }

        private protected override void ValidatePortableSelection(PortableFileDialogResult selection, bool multiple)
        {
            ValidatePortablePaths(selection, multiple);
            if (selection.FilterIndex != null || selection.Paths.Any(path => !Directory.Exists(path)))
                throw new InvalidDataException("The native folder chooser returned an invalid local folder selection.");
        }
    }
}
#endif
