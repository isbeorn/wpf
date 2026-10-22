extern alias WpfFork;

using System.Collections.Concurrent;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using Wpf.Portable.NativeHost;
using WpfFork::System.Windows;
using WpfFork::System.Windows.Controls;
using WpfFork::System.Windows.Data;
using WpfFork::System.Windows.Markup;
using WpfFork::System.Windows.Media;
using WpfFork::System.Windows.Media.Imaging;
using WpfFork::System.Windows.Threading;
using Color = WpfFork::System.Windows.Media.Color;
using Point = WpfFork::System.Windows.Point;

/// <summary>
/// Consumer lifecycle of a BorderBrush whose SolidColorBrush.Color is bound from markup (the N.I.N.A. UnitTextBox suffix pattern):
/// the brush keeps its live binding while the source border color changes between opaque and semitransparent styles and while
/// Border renders it through every pen branch or the complex border geometry. Success needs the public BindingStatus.Active,
/// the updated bound color, and the right pixels in both a RenderTargetBitmap snapshot and the native window.
/// </summary>
internal static class BorderBindingCases
{
    private const int ExpectedChecks = 4;
    private const int BandMargin = 6;

    private sealed record Step(string Label, Color Color);

    private static readonly Step[] Steps =
    [
        new("opaque-teal", Color.FromArgb(255, 0, 112, 99)),
        new("semitransparent-orange", Color.FromArgb(128, 255, 128, 0)),
        new("opaque-blue", Color.FromArgb(255, 48, 64, 224)),
        new("semitransparent-magenta", Color.FromArgb(64, 192, 32, 128)),
        new("opaque-green", Color.FromArgb(255, 0, 160, 80)),
    ];

    private const string ElementNameColor = "{Binding BorderBrush.Color, ElementName=PART_Source}";
    private const string AncestorColor = "{Binding BorderBrush.Color, RelativeSource={RelativeSource AncestorType={x:Type ContentControl}}}";

    private const string TemplatedControlTarget = """
        <Control x:Name="PART_Target" Width="60" Height="36" HorizontalAlignment="Left" OverridesDefaultStyle="True" BorderThickness="@THICKNESS">
          <Control.BorderBrush><SolidColorBrush Color="@COLOR" /></Control.BorderBrush>
          <Control.Template>
            <ControlTemplate TargetType="{x:Type Control}">
              <Border BorderBrush="{TemplateBinding BorderBrush}" BorderThickness="{TemplateBinding BorderThickness}" />
            </ControlTemplate>
          </Control.Template>
        </Control>
        """;

    private const string DirectBorderTarget = """
        <Border x:Name="PART_Target" Width="60" Height="36" HorizontalAlignment="Left" BorderThickness="@THICKNESS">
          <Border.BorderBrush><SolidColorBrush Color="@COLOR" /></Border.BorderBrush>
        </Border>
        """;

    private sealed record Variant(string Thickness, string TargetXaml, string ColorBinding, string Kind);

    internal static int Run(string[] args)
    {
        var checks = new ConcurrentQueue<Check>();
        var observations = new ConcurrentQueue<object>();
        bool completed = false;
        using var watchdog = new Timer(_ => { Write(); Environment.Exit(9); }, null, 40000, Timeout.Infinite);
        try
        {
            if (!OperatingSystem.IsLinux() || Environment.GetEnvironmentVariable("WPF_BORDER_BINDING_PRIVATE_X") != "1")
                throw new PlatformNotSupportedException("This fixture requires its explicitly owned private Xvfb runner.");
            using var native = new X11Fixture("little");
            NativeWindowHost.InitializeForCurrentThread();
            var dispatcher = Dispatcher.CurrentDispatcher;
            _ = dispatcher.BeginInvoke(new Action(() =>
            {
                try
                {
                    Scenario("border-bound-brush-templated-nonuniform-pens-follow-style-swaps",
                        () => Exercise(native, observations, "templated-nonuniform", new("1,2,3,4", TemplatedControlTarget, ElementNameColor, "templated")));
                    Scenario("border-bound-brush-templated-uniform-rectangle-follows-style-swaps",
                        () => Exercise(native, observations, "templated-uniform", new("3", TemplatedControlTarget, ElementNameColor, "templated")));
                    Scenario("border-bound-brush-ancestor-source-nonuniform-pens-follow-style-swaps",
                        () => Exercise(native, observations, "ancestor-nonuniform", new("1,2,3,4", TemplatedControlTarget, AncestorColor, "templated")));
                    Scenario("border-bound-brush-direct-border-nonuniform-pens-follow-style-swaps",
                        () => Exercise(native, observations, "direct-nonuniform", new("1,2,3,4", DirectBorderTarget, ElementNameColor, "direct")));
                    completed = true;
                }
                catch (Exception error) { checks.Enqueue(new("unhandled", "fail", error.ToString())); }
                finally { dispatcher.BeginInvokeShutdown(DispatcherPriority.Send); }
            }));
            Dispatcher.Run();
        }
        catch (Exception error) { checks.Enqueue(new("initialization", "fail", error.ToString())); }
        Write();
        return completed && checks.Count == ExpectedChecks && checks.All(check => check.status == "pass") ? 0 : 1;

        void Scenario(string name, Action action)
        {
            try { action(); checks.Enqueue(new(name, "pass", "Live bound border color, public BindingStatus.Active and painted pixels matched for every style step.")); }
            catch (Exception error) { checks.Enqueue(new(name, "fail", error.ToString())); }
        }

        void Write()
        {
            var framework = typeof(Border).Assembly; var core = typeof(Brush).Assembly;
            Console.WriteLine(JsonSerializer.Serialize(new
            {
                probe = "border-binding-context",
                scope = "Actual WPF Window, markup-created control template with a bound SolidColorBrush border brush, RenderTargetBitmap snapshots and native X11 pixels; no private inheritance-context inspection.",
                completed,
                expectedChecks = ExpectedChecks,
                runtime = new
                {
                    presentationFramework = new { path = framework.Location, mvid = framework.ManifestModule.ModuleVersionId },
                    presentationCore = new { path = core.Location, mvid = core.ManifestModule.ModuleVersionId },
                },
                checks,
                observations,
            }, new JsonSerializerOptions { WriteIndented = true }));
        }
    }

    private static void Exercise(X11Fixture native, ConcurrentQueue<object> observations, string scenario, Variant variant)
    {
        string xaml = $$"""
            <ControlTemplate xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation" xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml" TargetType="{x:Type ContentControl}">
              <StackPanel>
                {{variant.TargetXaml.Replace("@THICKNESS", variant.Thickness, StringComparison.Ordinal).Replace("@COLOR", variant.ColorBinding, StringComparison.Ordinal)}}
                <Control x:Name="PART_Source" Width="60" Height="12" HorizontalAlignment="Left" Margin="0,8,0,0" OverridesDefaultStyle="True" BorderThickness="0,0,0,1">
                  <Control.Template>
                    <ControlTemplate TargetType="{x:Type Control}">
                      <Border BorderBrush="{TemplateBinding BorderBrush}" BorderThickness="{TemplateBinding BorderThickness}" />
                    </ControlTemplate>
                  </Control.Template>
                </Control>
              </StackPanel>
            </ControlTemplate>
            """;
        var host = new ContentControl { Template = (ControlTemplate)XamlReader.Parse(xaml) };
        for (int index = 0; index < Steps.Length; index++) host.Resources["BorderBindingStepColor" + index] = Steps[index].Color;
        Require(host.ApplyTemplate(), "The markup template did not apply.");
        var source = host.Template.FindName("PART_Source", host) as Control ?? throw new InvalidOperationException("The markup template did not create the source part.");
        var target = host.Template.FindName("PART_Target", host) as FrameworkElement ?? throw new InvalidOperationException("The markup template did not create the target part.");
        var brush = BorderBrushOf(target) as SolidColorBrush ?? throw new InvalidOperationException("The markup border brush is not a SolidColorBrush.");
        BindingExpression original = BindingOperations.GetBindingExpression(brush, SolidColorBrush.ColorProperty)
            ?? throw new InvalidOperationException("The markup SolidColorBrush.Color binding was not attached.");
        Thickness thickness = ThicknessOf(target);

        Apply(Steps[0]);
        IntPtr xid = IntPtr.Zero;
        var window = new Window
        {
            Title = "Border bound brush " + scenario + " " + Guid.NewGuid().ToString("N"),
            Width = 100, Height = 90, ShowActivated = false, Background = Brushes.White, Content = host,
        };
        try
        {
            window.Show();
            xid = native.FindWindow(window.Title);
            Require(WaitFor(() => native.IsMapped(xid) && native.Pixel(xid, 95, 85) == 0x00ffffff), "The genuine Window did not reach native pixels.");
            Require(VisualTreeHelper.GetDpi(window).DpiScaleX == 1, "The fixture requires 96 DPI pixel mapping.");
            foreach (var step in Steps)
            {
                if (!ReferenceEquals(step, Steps[0])) Apply(step);
                bool settled = WaitFor(() => Settled(step));
                var expression = BindingOperations.GetBindingExpression(brush, SolidColorBrush.ColorProperty);
                Require(settled && ReferenceEquals(BorderBrushOf(target), brush) && ReferenceEquals(expression, original),
                    $"{scenario}/{step.Label}: bound brush did not follow the source style. status={expression?.Status.ToString() ?? "no binding"} color={brush.Color} expected={step.Color} sameBrush={ReferenceEquals(BorderBrushOf(target), brush)} sameExpression={ReferenceEquals(expression, original)}");
                Drain();
                // The independent native paint outcome is captured before the snapshot so a snapshot failure cannot hide it.
                var (nativeFailure, nativeSamples) = NativePixels(scenario, step);
                var (snapshotFailure, snapshotSha, png) = Snapshot(scenario, step);
                observations.Enqueue(new { scenario, step = step.Label, expected = step.Color.ToString(), bound = brush.Color.ToString(), status = expression!.Status.ToString(),
                    layoutOffset = VisualTreeHelper.GetOffset(target).ToString(), nativeSamples, nativeFailure, snapshotSha, snapshotFailure, png });
                Require(nativeFailure is null && snapshotFailure is null, string.Join(" | ", new[] { nativeFailure, snapshotFailure }.Where(f => f is not null)));
            }
        }
        finally { window.Close(); Drain(); }

        void Apply(Step step)
        {
            // Like themed N.I.N.A. styles: the setter brush takes its Color from a DynamicResource (a real markup ResourceExpression), so it
            // cannot be frozen and every element that applies the style renders its own live (unfrozen) brush instance.
            Style Themed() => (Style)XamlReader.Parse($$"""
                <Style xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation" xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml" TargetType="{x:Type Control}">
                  <Setter Property="BorderBrush">
                    <Setter.Value><SolidColorBrush Color="{DynamicResource BorderBindingStepColor{{Array.IndexOf(Steps, step)}}}" /></Setter.Value>
                  </Setter>
                </Style>
                """);
            source.Style = Themed(); host.Style = Themed();
        }

        bool Settled(Step step) =>
            BindingOperations.GetBindingExpression(brush, SolidColorBrush.ColorProperty)?.Status == BindingStatus.Active && brush.Color == step.Color;

        (string? Failure, string Sha, string? Png) Snapshot(string name, Step step)
        {
            int width = (int)Math.Ceiling(target.ActualWidth), height = (int)Math.Ceiling(target.ActualHeight);
            Require(width > 2 * BandMargin && height > 2 * BandMargin, $"{name}/{step.Label}: target has no layout.");
            Require(VisualTreeHelper.GetOffset(target) == default(Vector), $"{name}/{step.Label}: the target must sit at its parent's origin, but its layout offset is {VisualTreeHelper.GetOffset(target)}.");
            var raster = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
            raster.Render(target);
            byte[] pixels = new byte[width * height * 4];
            raster.CopyPixels(pixels, width * 4, 0);
            string sha = Convert.ToHexString(SHA256.HashData(pixels));
            string? png = null;
            if (Environment.GetEnvironmentVariable("WPF_BORDER_BINDING_OUTPUT") is { Length: > 0 } directory)
            {
                Directory.CreateDirectory(directory);
                png = Path.Combine(directory, $"{name}-{step.Label}.png");
                var encoder = new PngBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(raster));
                using var file = File.Create(png);
                encoder.Save(file);
            }
            int painted = 0, wrong = 0; string? firstWrong = null;
            foreach (var (band, x, y) in BandPixels(thickness, width, height))
            {
                int offset = (y * width + x) * 4;
                if (Matches(pixels.AsSpan(offset, 4), step.Color)) painted++;
                else { wrong++; firstWrong ??= $"{band}({x},{y}) BGRA={pixels[offset]},{pixels[offset + 1]},{pixels[offset + 2]},{pixels[offset + 3]}"; }
            }
            int center = ((height / 2) * width + width / 2) * 4;
            bool clearInside = pixels.AsSpan(center, 4).SequenceEqual(new byte[4]);
            string? failure = painted > 0 && wrong == 0 && clearInside ? null
                : $"{name}/{step.Label}: snapshot border pixels differ from the bound color {step.Color}: painted={painted} wrong={wrong} first={firstWrong} interiorClear={clearInside} pixelSha256={sha} png={png}";
            return (failure, sha, png);
        }

        (string? Failure, string Samples) NativePixels(string name, Step step)
        {
            var origin = target.TransformToAncestor(window).Transform(new Point(0, 0));
            int x0 = (int)Math.Round(origin.X), y0 = (int)Math.Round(origin.Y);
            int width = (int)Math.Ceiling(target.ActualWidth), height = (int)Math.Ceiling(target.ActualHeight);
            var samples = new[]
            {
                ("left", x0, y0 + height / 2), ("right", x0 + width - 1, y0 + height / 2),
                ("top", x0 + width / 2, y0), ("bottom", x0 + width / 2, y0 + height - 1),
            };
            string Describe() => $"origin=({x0},{y0}) " + string.Join(", ", samples.Select(s => $"{s.Item1}({s.Item2},{s.Item3})={native.Pixel(xid, s.Item2, s.Item3):X6}"));
            bool All() => samples.All(s => NativeMatches(native.Pixel(xid, s.Item2, s.Item3), step.Color));
            bool matched = WaitFor(All);
            string described = Describe();
            return (matched ? null : $"{name}/{step.Label}: native window pixels differ from the bound color {step.Color} over white: {described}", described);
        }
    }

    private static Brush? BorderBrushOf(FrameworkElement element) => element is Control control ? control.BorderBrush : ((Border)element).BorderBrush;
    private static Thickness ThicknessOf(FrameworkElement element) => element is Control control ? control.BorderThickness : ((Border)element).BorderThickness;

    private static IEnumerable<(string, int, int)> BandPixels(Thickness border, int width, int height)
    {
        for (int y = BandMargin; y < height - BandMargin; y++)
        {
            for (int x = 0; x < (int)Math.Ceiling(border.Left); x++) yield return ("left", x, y);
            for (int x = width - (int)Math.Ceiling(border.Right); x < width; x++) yield return ("right", x, y);
        }
        for (int x = BandMargin; x < width - BandMargin; x++)
        {
            for (int y = 0; y < (int)Math.Ceiling(border.Top); y++) yield return ("top", x, y);
            for (int y = height - (int)Math.Ceiling(border.Bottom); y < height; y++) yield return ("bottom", x, y);
        }
    }

    private static int Premultiply(int channel, int alpha) => (channel * alpha + 127) / 255;

    private static bool Matches(ReadOnlySpan<byte> bgra, Color color)
    {
        int alpha = color.A;
        return Math.Abs(bgra[3] - alpha) <= 1 && Math.Abs(bgra[2] - Premultiply(color.R, alpha)) <= 2
            && Math.Abs(bgra[1] - Premultiply(color.G, alpha)) <= 2 && Math.Abs(bgra[0] - Premultiply(color.B, alpha)) <= 2;
    }

    private static bool NativeMatches(uint pixel, Color color)
    {
        int alpha = color.A;
        int Over(int channel) => (channel * alpha + 255 * (255 - alpha) + 127) / 255;
        return Math.Abs((int)((pixel >> 16) & 255) - Over(color.R)) <= 3 && Math.Abs((int)((pixel >> 8) & 255) - Over(color.G)) <= 3
            && Math.Abs((int)(pixel & 255) - Over(color.B)) <= 3;
    }

    private static bool WaitFor(Func<bool> ready)
    {
        var deadline = Stopwatch.StartNew();
        var frame = new DispatcherFrame();
        var timer = new DispatcherTimer(TimeSpan.FromMilliseconds(5), DispatcherPriority.Background, (_, _) =>
        { if (ready() || deadline.Elapsed > TimeSpan.FromSeconds(3)) frame.Continue = false; }, Dispatcher.CurrentDispatcher);
        try { if (!ready()) Dispatcher.PushFrame(frame); }
        finally { timer.Stop(); }
        return ready();
    }

    private static void Drain()
    {
        bool ready = false;
        var timer = new DispatcherTimer(TimeSpan.FromMilliseconds(80), DispatcherPriority.Background, (_, _) => ready = true, Dispatcher.CurrentDispatcher);
        try { WaitFor(() => ready); }
        finally { timer.Stop(); }
    }

    private static void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
}
