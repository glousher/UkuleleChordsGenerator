using System.Text.RegularExpressions;

namespace UkuleleChordsGenerator.Chords;

public static class ChordVoicings
{
    private static readonly int[] Tuning = [7, 0, 4, 9];
    private static readonly Regex NamePattern = new(
        @"^([A-Ga-g])([#b♯♭]?)(maj7|m7|7|m)?$",
        RegexOptions.CultureInvariant);

    /// <summary>
    /// Finds a low-position voicing for standard G-C-E-A tuning.
    /// </summary>
    /// <returns>Four fret numbers in G-C-E-A order, or null if no voicing is available.</returns>
    public static int[]? Find(string? name)
    {
        Match match = NamePattern.Match(name?.Trim() ?? "");
        if (!match.Success)
        {
            return null;
        }

        int root = char.ToUpperInvariant(match.Groups[1].Value[0]) switch
        {
            'C' => 0, 'D' => 2, 'E' => 4, 'F' => 5,
            'G' => 7, 'A' => 9, 'B' => 11,
            _ => throw new InvalidOperationException("Note non reconnue.")
        };
        root = (root + (match.Groups[2].Value switch
        {
            "#" or "♯" => 1,
            "b" or "♭" => -1,
            _ => 0
        }) + 12) % 12;

        int[] intervals = match.Groups[3].Value switch
        {
            "m" => [0, 3, 7],
            "7" => [0, 4, 7, 10],
            "maj7" => [0, 4, 7, 11],
            "m7" => [0, 3, 7, 10],
            _ => [0, 4, 7]
        };
        int chordMask = intervals.Aggregate(0, (mask, interval) => mask | 1 << ((root + interval) % 12));
        int[][] candidates = Tuning
            .Select(note => Enumerable.Range(0, 13)
                .Where(fret => (chordMask & (1 << ((note + fret) % 12))) != 0)
                .ToArray())
            .ToArray();

        int[]? best = null;
        int bestSum = int.MaxValue;
        int bestHighestFret = int.MaxValue;
        foreach (int g in candidates[0])
        foreach (int c in candidates[1])
        foreach (int e in candidates[2])
        foreach (int a in candidates[3])
        {
            int[] frets = [g, c, e, a];
            int playedMask = 0;
            for (int i = 0; i < frets.Length; i++)
            {
                playedMask |= 1 << ((Tuning[i] + frets[i]) % 12);
            }

            if (playedMask != chordMask)
            {
                continue;
            }

            int[] pressed = frets.Where(fret => fret > 0).ToArray();
            int highest = pressed.Length == 0 ? 0 : pressed.Max();
            if (pressed.Length > 0 && highest - pressed.Min() > 3)
            {
                continue;
            }

            int sum = frets.Sum();
            if (sum < bestSum || (sum == bestSum && highest < bestHighestFret))
            {
                best = frets;
                bestSum = sum;
                bestHighestFret = highest;
            }
        }

        return best;
    }
}
