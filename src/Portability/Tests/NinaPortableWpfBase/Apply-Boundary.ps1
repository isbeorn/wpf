param([Parameter(Mandatory)][string] $Source)
$ErrorActionPreference = 'Stop'
$utf8 = [Text.UTF8Encoding]::new($false)
function Replace-Once([string] $Text, [string] $Before, [string] $After) {
    if ($Text.IndexOf($Before, [StringComparison]::Ordinal) -lt 0 -or $Text.IndexOf($Before, [StringComparison]::Ordinal) -ne $Text.LastIndexOf($Before, [StringComparison]::Ordinal)) { throw "Expected exactly one boundary: $Before" }
    $Text.Replace($Before, $After)
}
$path = "$Source/NINA.WPF.Base/SkySurvey/SkyMapRasterRenderer.cs"
$text = [IO.File]::ReadAllText($path).Replace("`r`n", "`n")
$start = $text.IndexOf('        private static readonly DrawingBrush BoundaryBrush')
$end = $text.IndexOf('        private readonly int height;', $start)
if ($start -lt 0 -or $end -lt 0) { throw 'Original renderer GDI resource boundary absent.' }
$resources = $text.Substring($start, $end - $start)
$names = @([regex]::Matches($resources, 'private static readonly \w+ (\w+) =') | ForEach-Object { $_.Groups[1].Value })
$text = $text.Remove($start, $end - $start)
foreach ($name in $names) { $text = [regex]::Replace($text, "\b$name\b", "WindowsResources.$name") }
$dsoStart = $text.IndexOf('        private static class DsoResources {')
$dsoEnd = $text.IndexOf('        private readonly record struct RasterCacheKey', $dsoStart)
if ($dsoStart -lt 0 -or $dsoEnd -lt 0) { throw 'Original DSO GDI resource boundary absent.' }
$dso = $text.Substring($dsoStart, $dsoEnd - $dsoStart).Replace('private static class DsoResources', 'internal static class DsoResources')
$text = $text.Remove($dsoStart, $dsoEnd - $dsoStart)
$text = $text.Replace('DsoResources.', 'WindowsResources.DsoResources.')
$holder = "        private static class WindowsResources {`n" + $resources.Replace('private static readonly', 'internal static readonly') + $dso + "        }`n`n"
$text = Replace-Once $text '        private readonly record struct RasterCacheKey' ($holder + '        private readonly record struct RasterCacheKey')
$text = Replace-Once $text "        private readonly Dictionary<RasterCacheKey, RasterCacheEntry> rasterCache = [];`n" ''
$text = Replace-Once $text "        private readonly LinkedList<RasterCacheKey> rasterCacheHistory = [];`n" ''
$text = Replace-Once $text "        private readonly Bitmap previewBitmap;`n" "        private readonly IDisposable windowsState;`n        private readonly SkyMapWpfDrawing portableDrawing;`n"
$ctorStart = $text.IndexOf('            previewBitmap = softwareComposition')
$ctorEnd = $text.IndexOf(': null;', $ctorStart)
if ($ctorStart -lt 0 -or $ctorEnd -lt 0) { throw 'Original renderer preview bitmap constructor absent.' }
$previewConstructor = $text.Substring($ctorStart, $ctorEnd + 7 - $ctorStart)
$text = $text.Remove($ctorStart, $ctorEnd + 7 - $ctorStart).Insert($ctorStart, "            if (OperatingSystem.IsLinux()) portableDrawing = new SkyMapWpfDrawing(width, height, softwareComposition);`n            else windowsState = CreateWindowsState(width, height, softwareComposition);")
$text = Replace-Once $text '            writeableBitmap.Dispatcher.VerifyAccess();' @'
            writeableBitmap.Dispatcher.VerifyAccess();
            if (OperatingSystem.IsLinux()) {
                portableDrawing.Render(writeableBitmap, scene, softwareComposition ? images : [], telescopePosition, softwareComposition, quality);
                return !softwareComposition && images.Count != 0 ? Composite(images, writeableBitmap) : writeableBitmap;
            }
            return RenderWindows(scene, images, telescopePosition, quality);
        }

        private ImageSource RenderWindows(
            SkyMapScene scene,
            IReadOnlyList<SkyMapImagePlacement> images,
            MediaPoint? telescopePosition,
            SkyMapRenderQuality quality) {
'@
$disposeStart = $text.IndexOf('        public void Dispose() {')
$disposeEnd = $text.IndexOf("            rasterCacheHistory.Clear();`n        }", $disposeStart)
if ($disposeStart -lt 0 -or $disposeEnd -lt 0) { throw 'Original renderer Dispose absent.' }
$disposeEnd += "            rasterCacheHistory.Clear();`n        }".Length
$originalDispose = $text.Substring($disposeStart, $disposeEnd - $disposeStart)
$disposeBody = $originalDispose.Substring($originalDispose.IndexOf("`n") + 1, $originalDispose.LastIndexOf("        }") - $originalDispose.IndexOf("`n") - 1)
$text = $text.Remove($disposeStart, $disposeEnd - $disposeStart).Insert($disposeStart, "        public void Dispose() {`n            portableDrawing?.Clear();`n            windowsState?.Dispose();`n        }")
$text = Replace-Once $text '        internal static Bitmap CreateRasterImage(BitmapSource source) {' '        internal static IDisposable CreateRasterImage(BitmapSource source) {'
$text = Replace-Once $text '            Bitmap bitmap = CreateRasterImage(source);' '            Bitmap bitmap = (Bitmap)CreateRasterImage(source);'
$text = Replace-Once $text ': image.RasterImage ?? GetRasterImage(image.Image, flipHorizontally: false);' ': (Bitmap)image.RasterImage ?? GetRasterImage(image.Image, flipHorizontally: false);'
$text = [regex]::Replace($text, '\bpreviewBitmap\b', 'State.previewBitmap')
$text = [regex]::Replace($text, '\brasterCacheHistory\b', 'State.rasterCacheHistory')
$text = [regex]::Replace($text, '\brasterCache\b', 'State.rasterCache')
function Indent([string] $Text) { (($Text.TrimEnd("`n").Split("`n") | ForEach-Object { '    ' + $_ }) -join "`n") }
$windowsState = @"
        private WindowsState State => (WindowsState)windowsState;

        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
        private static IDisposable CreateWindowsState(int width, int height, bool softwareComposition) {
            return new WindowsState(width, height, softwareComposition);
        }

        private sealed class WindowsState : IDisposable {
            internal readonly Dictionary<RasterCacheKey, RasterCacheEntry> rasterCache = [];
            internal readonly LinkedList<RasterCacheKey> rasterCacheHistory = [];
            internal readonly Bitmap previewBitmap;

            internal WindowsState(int width, int height, bool softwareComposition) {
$(Indent $previewConstructor)
            }

            public void Dispose() {
$(Indent $disposeBody)
            }
        }

"@.Replace("`r`n", "`n")
$text = Replace-Once $text '        private static class WindowsResources {' ($windowsState + '        private static class WindowsResources {')
[IO.File]::WriteAllText($path, $text, $utf8)
$path = "$Source/NINA.WPF.Base/SkySurvey/SkyMapImageCache.cs"
$text = [IO.File]::ReadAllText($path).Replace("`r`n", "`n")
$text = Replace-Once $text '        internal DrawingBitmap RasterImage { get; init; }' "        internal IDisposable RasterImage { get; init; }`n        internal bool IsDecodedCacheImage { get; init; }"
$text = Replace-Once $text '            DrawingBitmap rasterImage = null;' '            IDisposable rasterImage = null;'
$text = Replace-Once $text '            DrawingBitmap RasterImage,' '            IDisposable RasterImage,'
$text = Replace-Once $text "using DrawingBitmap = System.Drawing.Bitmap;`n" ''
if ($text.Contains('DrawingBitmap')) { throw 'Original cache retains a GDI bitmap type.' }
$text = Replace-Once $text '                    RasterImage = loaded.RasterImage' "                    RasterImage = loaded.RasterImage,`n                    IsDecodedCacheImage = true"
$text = Replace-Once $text '                rasterImage = SkyMapRasterRenderer.CreateRasterImage(image);' '                if (!OperatingSystem.IsLinux()) rasterImage = SkyMapRasterRenderer.CreateRasterImage(image);'
$text = Replace-Once $text '                    entry.RasterImage.Dispose();' '                    entry.RasterImage?.Dispose();'
$text = Replace-Once $text '            removed.RasterImage.Dispose();' '            removed.RasterImage?.Dispose();'
[IO.File]::WriteAllText($path, $text, $utf8)
[IO.File]::Copy("$PSScriptRoot/SkyMapWpfDrawing.cs", "$Source/NINA.WPF.Base/SkySurvey/SkyMapWpfDrawing.cs")
