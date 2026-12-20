using System.Resources;

namespace UkuleleChordsGenerator;

public static class Strings
{
    private static readonly ResourceManager Resources = new(
        "UkuleleChordsGenerator.Resources.Strings", typeof(Strings).Assembly);

    private static string Get(string key) =>
        Resources.GetString(key) ?? throw new MissingManifestResourceException($"Missing resource: {key}");

    public static string WindowTitle => Get(nameof(WindowTitle));
    public static string Brand => Get(nameof(Brand));
    public static string Heading => Get(nameof(Heading));
    public static string Description => Get(nameof(Description));
    public static string YourChord => Get(nameof(YourChord));
    public static string ChordName => Get(nameof(ChordName));
    public static string NameTooltip => Get(nameof(NameTooltip));
    public static string Examples => Get(nameof(Examples));
    public static string Positions => Get(nameof(Positions));
    public static string StringOrder => Get(nameof(StringOrder));
    public static string StringG => Get(nameof(StringG));
    public static string StringC => Get(nameof(StringC));
    public static string StringE => Get(nameof(StringE));
    public static string StringA => Get(nameof(StringA));
    public static string StringGTooltip => Get(nameof(StringGTooltip));
    public static string StringCTooltip => Get(nameof(StringCTooltip));
    public static string StringETooltip => Get(nameof(StringETooltip));
    public static string StringATooltip => Get(nameof(StringATooltip));
    public static string Legend => Get(nameof(Legend));
    public static string ExportButton => Get(nameof(ExportButton));
    public static string Preview => Get(nameof(Preview));
    public static string UnsupportedChord => Get(nameof(UnsupportedChord));
    public static string UntitledChord => Get(nameof(UntitledChord));
    public static string ExportDialog => Get(nameof(ExportDialog));
    public static string ExportFilename => Get(nameof(ExportFilename));
    public static string PngType => Get(nameof(PngType));
    public static string ExportSuccess => Get(nameof(ExportSuccess));
    public static string ExportError => Get(nameof(ExportError));
}
