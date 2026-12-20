using System.Globalization;
using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Platform;
using Avalonia.Controls.Shapes;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using SkiaSharp;

[assembly: AvaloniaTestApplication(typeof(UkuleleChordsGenerator.Tests.TestAppBuilder))]

namespace UkuleleChordsGenerator.Tests;

public class TestAppBuilder
{
    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>()
            .UseSkia()
            .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
            .With<IStorageProviderFactory>(WindowTests.CreateStorageProviderFactory);
}

public class WindowTests : IDisposable
{
    private static Func<Task<IStorageFile?>>? _pickFile;

    public void Dispose() => _pickFile = null;

    [AvaloniaFact]
    public void LosingFocusGeneratesChordAndPreservesPositionsForUnknownNames()
    {
        var window = new MainWindow();
        window.Show();
        var name = window.FindControl<TextBox>("ChordName")!;
        var status = window.FindControl<TextBlock>("ChordStatus")!;
        ComboBox[] strings =
        [
            window.FindControl<ComboBox>("StringG")!, window.FindControl<ComboBox>("StringC")!,
            window.FindControl<ComboBox>("StringE")!, window.FindControl<ComboBox>("StringA")!
        ];

        name.Focus();
        name.Text = "G7";
        strings[0].Focus();
        Assert.Equal(new[] { 0, 2, 1, 2 }, strings.Select(s => s.SelectedIndex - 1));
        Assert.Equal("", status.Text);

        strings[0].SelectedIndex = 5;
        name.Focus();
        name.Text = "Cdim";
        strings[0].Focus();
        Assert.Equal(new[] { 4, 2, 1, 2 }, strings.Select(s => s.SelectedIndex - 1));
        Assert.Equal(Strings.UnsupportedChord, status.Text);
        window.Close();
    }

    [AvaloniaTheory]
    [InlineData("fr-FR", "Atelier d'accords ukulélé", "Exporter en PNG")]
    [InlineData("en-US", "Ukulele Chord Studio", "Export as PNG")]
    [InlineData("es-MX", "Taller de acordes de ukelele", "Exportar como PNG")]
    [InlineData("de-DE", "Ukulele-Akkordwerkstatt", "Als PNG exportieren")]
    [InlineData("it-IT", "Laboratorio di accordi per ukulele", "Esporta in PNG")]
    [InlineData("pt-BR", "Oficina de acordes de ukulele", "Exportar como PNG")]
    [InlineData("nl-NL", "Ukulele Chord Studio", "Export as PNG")]
    [InlineData("", "Ukulele Chord Studio", "Export as PNG")]
    public void WindowUsesTheSystemLanguage(string culture, string title, string export)
    {
        CultureInfo originalCulture = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(culture);
            var window = new MainWindow();
            window.Show();
            Assert.Equal(title, window.Title);
            Assert.Equal(export, window.FindControl<Button>("ExportButton")!.Content);
            window.Close();
        }
        finally
        {
            CultureInfo.CurrentUICulture = originalCulture;
        }
    }

    [AvaloniaFact]
    public void DiagramShowsMutedOpenAndHighFretPositions()
    {
        var window = new MainWindow();
        window.Show();
        var name = window.FindControl<TextBox>("ChordName")!;
        var title = window.FindControl<TextBlock>("DiagramTitle")!;
        var canvas = window.FindControl<Canvas>("DiagramCanvas")!;
        name.Text = " ";
        Dispatcher.UIThread.RunJobs();
        Assert.Equal(Strings.UntitledChord, title.Text);

        window.FindControl<ComboBox>("StringG")!.SelectedIndex = 0;
        window.FindControl<ComboBox>("StringC")!.SelectedIndex = 1;
        window.FindControl<ComboBox>("StringE")!.SelectedIndex = 6;
        window.FindControl<ComboBox>("StringA")!.SelectedIndex = 8;

        string?[] labels = canvas.Children.OfType<TextBlock>().Select(label => label.Text).ToArray();
        Assert.Contains("×", labels);
        Assert.Contains("○", labels);
        Assert.Contains("5", labels);
        Assert.Equal(2, canvas.Children.OfType<Ellipse>().Count());
        Assert.Equal(244, canvas.Height);

        window.FindControl<ComboBox>("StringE")!.SelectedIndex = 2;
        window.FindControl<ComboBox>("StringA")!.SelectedIndex = 21;
        Assert.Equal(948, canvas.Height);
        Assert.DoesNotContain(canvas.Children.OfType<TextBlock>(), label => label.Text == "5");
        window.Close();
    }

    [AvaloniaFact]
    public void ExportWritesAnActualPngAndReportsSuccess()
    {
        var output = new MemoryStream();
        IStorageFile file = Fake<IStorageFile>(method => method.Name switch
        {
            nameof(IStorageFile.OpenWriteAsync) => Task.FromResult<Stream>(output),
            _ => throw new NotSupportedException(method.Name)
        });
        SetSavePicker(() => Task.FromResult<IStorageFile?>(file));
        var window = new MainWindow();
        window.Show();
        window.UpdateLayout();

        ClickExport(window);

        Assert.Equal(Strings.ExportSuccess, window.FindControl<TextBlock>("ExportStatus")!.Text);
        byte[] png = output.ToArray();
        Assert.True(png.Length > 1000);
        Assert.Equal(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }, png.Take(8));
        using var bitmap = new Bitmap(new MemoryStream(png));
        Assert.Equal(720, bitmap.PixelSize.Width);
        Assert.True(bitmap.PixelSize.Height > 0);
        using var decoded = SKBitmap.Decode(png);
        Assert.Contains(decoded.Pixels, pixel => pixel.Alpha == 255 && pixel.Red < 100 && pixel.Green < 100 && pixel.Blue < 100);
        Assert.Contains(decoded.Pixels, pixel => pixel.Alpha == 255 && pixel.Red == 255 && pixel.Green == 255 && pixel.Blue == 255);
        window.Close();
    }

    [AvaloniaFact]
    public void CancelledExportClearsPreviousStatus()
    {
        SetSavePicker(() => Task.FromResult<IStorageFile?>(null));
        var window = new MainWindow();
        window.Show();
        var status = window.FindControl<TextBlock>("ExportStatus")!;
        status.Text = "previous";
        ClickExport(window);
        Assert.Equal("", status.Text);
        window.Close();
    }

    [AvaloniaTheory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void ExportReportsFilePickerAndWriteErrors(bool failOnWrite, bool unauthorized)
    {
        Exception error = unauthorized ? new UnauthorizedAccessException("denied") : new IOException("disk error");
        IStorageFile file = Fake<IStorageFile>(method => method.Name switch
        {
            nameof(IStorageFile.OpenWriteAsync) => Task.FromException<Stream>(error),
            _ => throw new NotSupportedException(method.Name)
        });
        SetSavePicker(() => failOnWrite
            ? Task.FromResult<IStorageFile?>(file)
            : Task.FromException<IStorageFile?>(error));
        var window = new MainWindow();
        window.Show();
        window.UpdateLayout();

        ClickExport(window);

        Assert.Equal(string.Format(Strings.ExportError, error.Message),
            window.FindControl<TextBlock>("ExportStatus")!.Text);
        window.Close();
    }

    private static void ClickExport(MainWindow window) =>
        window.FindControl<Button>("ExportButton")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

    private static void SetSavePicker(Func<Task<IStorageFile?>> pick)
    {
        _pickFile = pick;
    }

    internal static IStorageProviderFactory CreateStorageProviderFactory()
    {
        IStorageProvider provider = Fake<IStorageProvider>(method => method.Name switch
        {
            nameof(IStorageProvider.SaveFilePickerAsync) =>
                (_pickFile ?? throw new InvalidOperationException("No save picker configured."))(),
            _ => throw new NotSupportedException(method.Name)
        });
        return Fake<IStorageProviderFactory>(method => method.Name switch
        {
            nameof(IStorageProviderFactory.CreateProvider) => provider,
            _ => throw new NotSupportedException(method.Name)
        });
    }

    private static T Fake<T>(Func<MethodInfo, object?> invoke) where T : class
    {
        object instance = DispatchProxy.Create(typeof(T), typeof(StubProxy));
        ((StubProxy)instance).InvokeMethod = invoke;
        return (T)instance;
    }

    public class StubProxy : DispatchProxy
    {
        public required Func<MethodInfo, object?> InvokeMethod { get; set; }

        protected override object? Invoke(MethodInfo? targetMethod, object?[]? args) =>
            InvokeMethod(targetMethod ?? throw new InvalidOperationException("Missing method."));
    }
}
