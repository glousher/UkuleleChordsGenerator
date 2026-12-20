using UkuleleChordsGenerator.Chords;

namespace UkuleleChordsGenerator.Tests;

public class ChordVoicingsTests
{
    [Theory]
    [InlineData("C", 0, 0, 0, 3)]
    [InlineData("Am", 2, 0, 0, 0)]
    [InlineData("G7", 0, 2, 1, 2)]
    [InlineData("Cmaj7", 0, 0, 0, 2)]
    [InlineData("Am7", 0, 0, 0, 0)]
    public void FindsCommonLowPositions(string name, int g, int c, int e, int a)
    {
        Assert.Equal(new[] { g, c, e, a }, ChordVoicings.Find(name));
    }

    [Fact]
    public void AllSupportedChordsContainEveryRequiredNote()
    {
        string[] roots = ["C", "C#", "D", "Eb", "E", "F", "F#", "G", "Ab", "A", "Bb", "B"];
        (string suffix, int[] intervals)[] qualities =
        [
            ("", [0, 4, 7]), ("m", [0, 3, 7]), ("7", [0, 4, 7, 10]),
            ("maj7", [0, 4, 7, 11]), ("m7", [0, 3, 7, 10])
        ];
        int[] tuning = [7, 0, 4, 9];

        for (int root = 0; root < roots.Length; root++)
        {
            foreach (var (suffix, intervals) in qualities)
            {
                string name = roots[root] + suffix;
                int[]? frets = ChordVoicings.Find(name);
                Assert.True(frets is not null, $"Aucune position pour {name}");
                Assert.Equal(4, frets.Length);
                Assert.All(frets, fret => Assert.InRange(fret, 0, 12));
                int[] actual = frets.Select((fret, i) => (tuning[i] + fret) % 12).Distinct().Order().ToArray();
                int[] expected = intervals.Select(interval => (root + interval) % 12).Order().ToArray();
                Assert.Equal(expected, actual);
                int[] pressed = frets.Where(fret => fret > 0).ToArray();
                Assert.True(pressed.Length == 0 || pressed.Max() - pressed.Min() <= 3, name);
            }
        }
    }

    [Fact]
    public void AccidentalsAndWhitespaceAreRecognized()
    {
        Assert.Equal(ChordVoicings.Find("Bbmaj7"), ChordVoicings.Find(" b♭maj7 "));
        Assert.Equal(ChordVoicings.Find("F#m7"), ChordVoicings.Find("F♯m7"));
        Assert.Equal(ChordVoicings.Find("C"), ChordVoicings.Find("B#"));
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("H")]
    [InlineData("Cdim")]
    [InlineData("Cmaj")]
    [InlineData("C7extra")]
    public void UnsupportedNamesAreRejected(string? name)
    {
        Assert.Null(ChordVoicings.Find(name));
    }

}
