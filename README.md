# Ukulele Chord Studio

A cross-platform desktop application for creating and exporting ukulele chord
diagrams. Built with Avalonia and .NET, it runs on Windows, macOS, and Linux.

## Functional guide

### Create a chord diagram

The application starts with a C chord. The four strings are shown from left to
right in standard **G–C–E–A** tuning.

![The chord editor showing a C chord](docs/images/chord-editor.png)

To generate another chord:

1. Enter a chord name, such as `G7`, in **Chord name**.
2. Leave the field by clicking elsewhere or pressing Tab. The application
   proposes a fingering and updates the diagram.
3. Optionally adjust individual string positions using the dropdowns.

![The chord editor after generating a G7 chord](docs/images/generated-chord.png)

Automatic generation recognizes these chord types:

| Type | Examples |
| --- | --- |
| Major | `C`, `F#`, `Bb` |
| Minor | `Am`, `F#m` |
| Dominant seventh | `G7` |
| Major seventh | `Cmaj7`, `Bbmaj7` |
| Minor seventh | `Am7`, `F#m7` |

Use note letters `A`–`G`, optionally followed by `#`, `b`, `♯`, or `♭`.
Note letters are case-insensitive; suffixes such as `m` and `maj7` are
case-sensitive. If a name is not recognized or no position is available, a
message appears and the string positions are unchanged.

### Edit positions manually

Each dropdown represents one string:

- **0** means an open string, shown as a circle above the grid.
- **X** means a muted string, shown as a cross.
- **1–20** specify the fret to press, shown as a filled dot.

The preview updates as positions or the chord name change. The grid expands to
fit the selected frets. If all pressed frets are above the fourth fret, the
first displayed fret number appears to the left of the grid.

Leaving the chord-name field generates the chord again, replacing the current
positions when the name is recognized.

### Export an image

Select **Export as PNG** and choose where to save the image. The exported PNG
contains the chord name and diagram on a white background; it does not include
the editor controls. The image is rendered at 192 DPI. Cancelling the save
dialog leaves the current diagram unchanged.

### Languages

The interface follows the system UI language: English, French, Spanish, German,
Italian, and Portuguese are available. English is used when the system
language is unavailable or unsupported. Restart the application after
changing the system language.

## Technical guide

### Prerequisites and running

- .NET 10 SDK or a newer SDK.
- A graphical desktop environment on Windows, macOS, or Linux.
- Network access to NuGet for the initial package restore.

From the repository root:

```sh
dotnet build UkuleleChordsGenerator.sln
dotnet run --project src/UkuleleChordsGenerator
```

The projects target .NET 10. The executable allows roll-forward to a newer
major .NET runtime if .NET 10 is not installed.

### Solution structure

| Project | Responsibility |
| --- | --- |
| [`src/UkuleleChordsGenerator`](src/UkuleleChordsGenerator) | Avalonia desktop UI, live diagram rendering, localization, and PNG export |
| [`src/UkuleleChordsGenerator.Chords`](src/UkuleleChordsGenerator.Chords) | UI-independent chord-voicing library |
| [`tests/UkuleleChordsGenerator.Tests`](tests/UkuleleChordsGenerator.Tests) | xUnit tests for the library, localization, and headless UI |

[`UkuleleChordsGenerator.sln`](UkuleleChordsGenerator.sln) includes all three
projects. UI strings are stored in `.resx` files under
[`Resources`](src/UkuleleChordsGenerator/Resources); the neutral resources are
English.

### Chord-voicing library

Reference the `UkuleleChordsGenerator.Chords` project from a .NET 10 project:

```csharp
using UkuleleChordsGenerator.Chords;

int[]? frets = ChordVoicings.Find("Am"); // [2, 0, 0, 0], in G-C-E-A order
```

`Find` returns four fret numbers, with `0` for an open string, or `null` for an
unsupported name or when no voicing is found. The search:

- considers frets 0–12 without muting strings;
- requires every note of the chord to be present;
- limits the span between pressed frets to three frets;
- prefers the lowest sum of fret numbers, then the lowest highest fret.

The manual editor supports frets 1–20 and muted strings independently of
these automatic-generation limits.

### Tests and coverage

Run all tests from the repository root:

```sh
dotnet test UkuleleChordsGenerator.sln
```

The tests cover chord generation, input handling, localization, diagram
rendering, and PNG export. UI tests use Avalonia's headless platform; the
export tests simulate the file picker and write to an in-memory stream rather
than testing the operating system's native dialog.

To collect line and branch coverage with Coverlet:

```sh
dotnet test tests/UkuleleChordsGenerator.Tests/UkuleleChordsGenerator.Tests.csproj --collect:"XPlat Code Coverage" --results-directory tests/UkuleleChordsGenerator.Tests/TestResults
```

The `coverage.cobertura.xml` report is written under `TestResults` in a
run-specific directory. Coverage totals can include Avalonia-generated XAML
code.

The screenshots above were captured from the application using Avalonia's
headless renderer.
