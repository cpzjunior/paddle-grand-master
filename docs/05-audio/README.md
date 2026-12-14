| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 5. Audio: sounds and music without audio files

The game ships no `.wav` or `.mp3` files. Every sound is **synthesized in code** when the
game starts and handed to MonoGame as a `SoundEffect`.

## How a sound is made

Sound is a list of numbers (*samples*), tens of thousands per second, describing how the
speaker moves. `ToneGenerator` writes those numbers:

1. **Oscillator:** a repeating wave. A *square* wave sounds buzzy (the classic arcade); a
   *triangle* wave sounds soft, closer to a flute.
2. **Envelope:** how loud the sound is over time. A quick rise avoids clicks; the fade-out
   gives the "blip".
3. **16-bit PCM:** each sample becomes a number between -32768 and 32767, the format
   MonoGame plays.

The paddle hit gets higher as the ball speeds up: the audio tells the player the rally is
heating up.

## The music

`Audio/Music/` holds a tiny synthesizer:

- `Song` and `Note` describe music as data (pitch, start, length, instrument).
- `MenuTheme` is the score: 16 bars at 110 BPM, chords C - Am - F - G and a contrasting
  middle section.
- `SongRenderer` turns the score into samples: lead, broken chords, bass and a soft kick
  drum, then a gentle low-pass filter.

### Rules that keep it pleasant for hours

| Rule | Why | Checked by |
|---|---|---|
| Melody only on C D E G A (pentatonic scale) | No dissonant notes | `MusicTests` |
| Nothing above G5 (784 Hz) | High pitches tire the ear | `MusicTests` |
| Triangle waves and a low-pass filter | Soft timbre, no harshness | — |
| Rests and a section without drums | The ear gets breaks | — |
| Peak level 0.55; music at 60% of the effects volume | Never louder than the game | `MusicTests` (peak) |

`MusicService` loops it with fades: it plays on menus, fades out during matches and
resumes where it stopped.

Previous: [4. Tournament design](../04-tournament/README.md) · Back to the [README](../../README.md)
