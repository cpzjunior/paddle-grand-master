using System.Collections.Generic;

namespace PaddleGrandMaster.Audio.Music;

/// <summary>
/// The menu music: an original 16-bar loop composed for this game.
/// </summary>
/// <remarks>
/// Choices that keep it pleasant for hours:
/// <list type="bullet">
/// <item>Relaxed tempo (110 BPM) and the friendly chord loop C - Am - F - G.</item>
/// <item>Melody only on the C major pentatonic scale (C D E G A): no clashing notes.</item>
/// <item>Nothing above G5 (784 Hz): no piercing highs.</item>
/// <item>Rests and a contrasting middle section, so the ear gets breaks.</item>
/// </list>
/// </remarks>
public static class MenuTheme
{
    /// <summary>Highest MIDI note the melody may use (G5).</summary>
    public const int HighestNote = 79;

    private const int BeatsPerBar = 4;

    // Chords as (bass root, arpeggio notes); MIDI numbers.
    private static readonly (int Bass, int[] Arp) C = (48, new[] { 60, 64, 67, 72 });
    private static readonly (int Bass, int[] Arp) Am = (45, new[] { 57, 60, 64, 69 });
    private static readonly (int Bass, int[] Arp) F = (41, new[] { 53, 57, 60, 65 });
    private static readonly (int Bass, int[] Arp) G = (43, new[] { 55, 59, 62, 67 });
    private static readonly (int Bass, int[] Arp) Em = (40, new[] { 52, 55, 59, 64 });

    /// <summary>Builds the song.</summary>
    public static Song Create()
    {
        var chords = new[]
        {
            C, Am, F, G, // A
            C, Am, F, G, // A'
            F, G, Em, Am, // B: contrast, no kick drum
            C, Am, F, G, // A''
        };

        // Melody per bar: (MIDI note or 0 for a rest, length in beats). Each bar sums to 4 beats.
        var melody = new (int Midi, float Beats)[][]
        {
            new[] { (72, 1f), (76, 1f), (79, 2f) },
            new[] { (76, 1f), (74, 1f), (72, 2f) },
            new[] { (69, 1.5f), (72, 0.5f), (74, 2f) },
            new[] { (74, 1f), (0, 1f), (67, 2f) },

            new[] { (72, 1f), (76, 1f), (79, 1f), (76, 1f) },
            new[] { (74, 0.5f), (72, 0.5f), (69, 1f), (72, 2f) },
            new[] { (69, 1f), (72, 1f), (74, 1f), (76, 1f) },
            new[] { (74, 3f), (0, 1f) },

            new[] { (0, 1f), (72, 1f), (69, 1f), (72, 1f) },
            new[] { (74, 2f), (67, 2f) },
            new[] { (0, 1f), (76, 1f), (74, 1f), (72, 1f) },
            new[] { (69, 3f), (0, 1f) },

            new[] { (72, 1f), (76, 1f), (79, 2f) },
            new[] { (76, 1f), (79, 1f), (76, 1f), (74, 1f) },
            new[] { (72, 1f), (69, 1f), (72, 2f) },
            new[] { (74, 2f), (67, 1f), (0, 1f) },
        };

        var notes = new List<Note>();
        for (var bar = 0; bar < chords.Length; bar++)
        {
            var start = bar * BeatsPerBar;
            var chord = chords[bar];
            var isContrastSection = bar is >= 8 and < 12;

            AddBass(notes, chord.Bass, start);
            AddArpeggio(notes, chord.Arp, start);
            if (!isContrastSection)
            {
                notes.Add(new Note(Instrument.Kick, 0, start, 0.5f));
                notes.Add(new Note(Instrument.Kick, 0, start + 2, 0.5f));
            }

            var beat = (float)start;
            foreach (var (midi, length) in melody[bar])
            {
                if (midi > 0)
                {
                    notes.Add(new Note(Instrument.Lead, midi, beat, length));
                }

                beat += length;
            }
        }

        return new Song(110f, chords.Length * BeatsPerBar, notes);
    }

    /// <summary>Two half notes per bar on the chord root.</summary>
    private static void AddBass(List<Note> notes, int root, int barStart)
    {
        notes.Add(new Note(Instrument.Bass, root, barStart, 1.8f));
        notes.Add(new Note(Instrument.Bass, root, barStart + 2, 1.8f));
    }

    /// <summary>Eight eighth notes going up and down the chord.</summary>
    private static void AddArpeggio(List<Note> notes, int[] chord, int barStart)
    {
        var pattern = new[] { 0, 1, 2, 3, 2, 1, 0, 1 };
        for (var i = 0; i < pattern.Length; i++)
        {
            notes.Add(new Note(Instrument.Arpeggio, chord[pattern[i]], barStart + i * 0.5f, 0.45f));
        }
    }
}
