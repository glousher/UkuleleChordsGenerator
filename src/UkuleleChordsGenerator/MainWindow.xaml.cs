using System.IO;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using UkuleleChordsGenerator.Chords;

namespace UkuleleChordsGenerator;

public partial class MainWindow : Window
{
    private const double FirstStringX = 72;
    private const double StringSpacing = 72;
    private const double GridTop = 50;
    private const double FretHeight = 44;
    private readonly ComboBox[] _strings;
    private static readonly Brush Ink = new SolidColorBrush(Color.FromRgb(38, 58, 56));

    public MainWindow()
    {
        InitializeComponent();

        _strings = [StringG, StringC, StringE, StringA];
        foreach (ComboBox stringBox in _strings)
        {
            stringBox.Items.Add("X");
            for (int fret = 0; fret <= 20; fret++)
            {
                stringBox.Items.Add(fret.ToString());
            }

            stringBox.SelectedIndex = 1;
            stringBox.SelectionChanged += (_, _) => UpdateDiagram();
        }

        StringA.SelectedIndex = 4;
        ChordName.TextChanged += (_, _) =>
        {
            ChordStatus.Text = "";
            UpdateDiagram();
        };
        ChordName.LostFocus += (_, _) => GenerateChord();
        UpdateDiagram();
    }

    private void GenerateChord()
    {
        int[]? positions = ChordVoicings.Find(ChordName.Text);
        if (positions is null)
        {
            ChordStatus.Text = Strings.UnsupportedChord;
            return;
        }

        for (int i = 0; i < _strings.Length; i++)
        {
            _strings[i].SelectedIndex = positions[i] + 1;
        }

        ChordStatus.Text = "";
    }

    private void UpdateDiagram()
    {
        DiagramTitle.Text = string.IsNullOrWhiteSpace(ChordName.Text)
            ? Strings.UntitledChord
            : ChordName.Text.Trim();

        int[] positions = _strings.Select(stringBox => stringBox.SelectedIndex - 1).ToArray();
        int[] frettedPositions = positions.Where(position => position > 0).ToArray();
        int firstFret = frettedPositions.Length > 0 && frettedPositions.Min() > 4
            ? frettedPositions.Min()
            : 1;
        int fretCount = frettedPositions.Length == 0
            ? 4
            : Math.Max(4, frettedPositions.Max() - firstFret + 1);
        double gridBottom = GridTop + fretCount * FretHeight;

        DiagramCanvas.Children.Clear();
        DiagramCanvas.Height = gridBottom + 18;

        for (int i = 0; i < 4; i++)
        {
            double x = FirstStringX + i * StringSpacing;
            AddLine(x, GridTop, x, gridBottom, 1.5);

            if (positions[i] <= 0)
            {
                AddLabel(positions[i] == 0 ? "○" : "×", x - 18, 8, 36, 24);
            }
            else
            {
                double y = GridTop + (positions[i] - firstFret + 0.5) * FretHeight;
                var dot = new Ellipse { Width = 22, Height = 22, Fill = Ink };
                Canvas.SetLeft(dot, x - 11);
                Canvas.SetTop(dot, y - 11);
                DiagramCanvas.Children.Add(dot);
            }
        }

        for (int i = 0; i <= fretCount; i++)
        {
            double y = GridTop + i * FretHeight;
            AddLine(FirstStringX, y, FirstStringX + 3 * StringSpacing, y,
                i == 0 && firstFret == 1 ? 5 : 1.5);
        }

        if (firstFret > 1)
        {
            AddLabel(firstFret.ToString(), 10, GridTop + 10, 52, 16);
        }
    }

    private void AddLine(double x1, double y1, double x2, double y2, double thickness)
    {
        DiagramCanvas.Children.Add(new Line
        {
            StartPoint = new Point(x1, y1),
            EndPoint = new Point(x2, y2),
            Stroke = Ink,
            StrokeThickness = thickness
        });
    }

    private void AddLabel(string text, double left, double top, double width, double fontSize)
    {
        var label = new TextBlock
        {
            Text = text,
            Width = width,
            FontSize = fontSize,
            TextAlignment = TextAlignment.Center,
            Foreground = Ink
        };
        Canvas.SetLeft(label, left);
        Canvas.SetTop(label, top);
        DiagramCanvas.Children.Add(label);
    }

    private async void ExportClick(object? sender, RoutedEventArgs e)
    {
        try
        {
            ExportStatus.Text = "";
            var file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = Strings.ExportDialog,
                SuggestedFileName = Strings.ExportFilename,
                DefaultExtension = "png",
                FileTypeChoices = [new FilePickerFileType(Strings.PngType) { Patterns = ["*.png"] }]
            });
            if (file is null)
            {
                return;
            }

            var bounds = Diagram.Bounds;
            using var bitmap = new RenderTargetBitmap(
                new PixelSize((int)Math.Ceiling(bounds.Width * 2), (int)Math.Ceiling(bounds.Height * 2)),
                new Vector(192, 192));
            bitmap.Render(Diagram);
            await using var stream = await file.OpenWriteAsync();
            bitmap.Save(stream);
            ExportStatus.Foreground = Brushes.DarkGreen;
            ExportStatus.Text = Strings.ExportSuccess;
        }
        catch (IOException exception)
        {
            ExportStatus.Foreground = Brushes.DarkRed;
            ExportStatus.Text = string.Format(Strings.ExportError, exception.Message);
        }
        catch (UnauthorizedAccessException exception)
        {
            ExportStatus.Foreground = Brushes.DarkRed;
            ExportStatus.Text = string.Format(Strings.ExportError, exception.Message);
        }
    }
}
