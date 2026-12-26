| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# Paddle Grand Master: The World Circuit

A Pong-inspired single-player arcade game built with MonoGame (C#/.NET). Climb from the
Regional Circuit to the Universal Tournament against CPU rivals with their own styles, or
set up a quick match exactly the way you like.

This is also a **didactic game**, built with the skill
[create-didactic-monogame](https://github.com/cpzjunior/skills/tree/main/game-development/create-didactic-monogame): the code is fully
documented, and the [documentation](#learn-from-the-code) explains how and why it is built
this way.

## Features

- **Tournament:** Regional (beginner) → National → World → Universal. Brackets of 8,
  fictional rivals with names, countries and play styles. Each stage changes the physics,
  not only the rivals; the Universal Tournament brings gravity, shrinking paddles and
  double balls. A trophy ceremony celebrates every title.
- **Quick match:** points per set, number of sets, win by 2, paddle size and distance from
  the center, ball speed and acceleration, CPU difficulty and special rules (strong
  gravity, double ball, shrinking paddles, cosmic chaos).
- **Options:** 5 languages (English, Português, Español, Italiano, Deutsch); master, music
  and effects volumes; keyboard, mouse or gamepad; fullscreen; 4 color themes; paddle color;
  and a switch for motion effects.
- **No sound files:** effects and menu music are synthesized in code.

## Screenshots

<table>
<tr>
<td align="center"><img src="docs/media/images/screenshot-20261222-075527.png" alt="Main menu"><br><sub>Main menu</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261222-075538.png" alt="Match"><br><sub>Match</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261222-075558.png" alt="Boosted ball"><br><sub>Boosted ball</sub></td>
</tr>
<tr>
<td align="center"><img src="docs/media/images/screenshot-20261222-075655.png" alt="Championship screen"><br><sub>Championship screen</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261222-075658.png" alt="Regional Circuit bracket"><br><sub>Regional Circuit bracket</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261222-075633.png" alt="Arena rule: Strong gravity"><br><sub>Arena rule: Strong gravity</sub></td>
</tr>
</table>

## Videos

> **Note:** the videos have no sound. MonoGame does not expose the mixed audio output, so the game's recorder (F3) captures only the picture.

Click an image to open the video.

<table>
<tr>
<td align="center"><a href="docs/media/videos/video-20261222-075735.mp4"><img src="docs/media/images/screenshot-20261222-075749.png" alt="Regional Circuit quarterfinal"></a><br><sub>▶ Regional Circuit quarterfinal</sub></td>
<td align="center"><a href="docs/media/videos/video-20261222-075951.mp4"><img src="docs/media/images/screenshot-20261222-075617.png" alt="Double ball"></a><br><sub>▶ Double ball</sub></td>
<td align="center"><a href="docs/media/videos/video-20261222-075824.mp4"><img src="docs/media/images/screenshot-20261222-075538.png" alt="Shrinking paddles"></a><br><sub>▶ Shrinking paddles</sub></td>
</tr>
</table>

## Requirements

The desktop game only needs the [.NET 10 SDK](https://dotnet.microsoft.com/download). The other
versions are optional:

| Version | Project | MonoGame | Install besides .NET |
|---|---|---|---|
| Desktop (Windows, Linux, macOS) | `src/PaddleGrandMaster` | DesktopGL 3.8.6.1 | Nothing |
| Browser | `src/PaddleGrandMaster.Web` | WebGL2 3.8.7-preview.1 (a preview) | `wasm-tools` workload |
| Android 9 or newer | `src/PaddleGrandMaster.Android` | Android 3.8.6.1 | `android` workload, Android SDK and a JDK |

The commands are in [Build the browser and Android versions](docs/03-how-to/README.md#build-the-browser-and-android-versions).

## Run

```bash
dotnet run --project src/PaddleGrandMaster
dotnet test
```

The first build restores the MonoGame content tools (`.config/dotnet-tools.json`) and
builds the fonts.

## How to play

| | Keyboard | Mouse | Gamepad | Touch |
|---|---|---|---|---|
| Move the paddle | W/S or arrows | Move up and down | Left stick or D-pad | Finger on the left half |
| Menus | Arrows, Enter, Esc | Hover, click, wheel | D-pad, A, B | Buttons on the screen, or two taps on the row |
| Boost (when the bar is full) | Space | Left click | A or X | Tap the right half |
| Pause | Esc or P | — | Start | Button at the top |
| Fullscreen | F11 or Alt+Enter | — | — | — |
| Screenshot | F2 | — | — | — |
| Record video (needs ffmpeg) | F3 | — | — | — |

Choose the control scheme in **Options**. The bounce angle depends on where the ball hits
your paddle: hit it with the edge to send sharp shots. Every return charges your **boost**
bar (edge hits charge more); when it is full, arm it and your next return flies much faster.

In Debug builds, **F9** wins and **F10** loses the current match, handy for exploring the
later stages ([details](docs/04-tournament/README.md#debug-mode)). To start the career
over, use **Reset career** on the tournament screen.

## Learn from the code

| Chapter | What you will learn |
|---|---|
| [1. Architecture](docs/01-architecture/README.md) | Layers, the "Core doesn't know MonoGame" rule, patterns, comparison with business applications |
| [2. The life of a frame](docs/02-game-loop/README.md) | The game loop, fixed time step, input, scenes, swept collision |
| [3. How-to recipes](docs/03-how-to/README.md) | Add a screen, a text, a language, an option, a rule, a sound; tune the difficulty |
| [4. Tournament design](docs/04-tournament/README.md) | Stages, rivals, bracket, trophy, debug mode and the seed-based save |
| [5. Audio](docs/05-audio/README.md) | How sounds and music are synthesized without files |

Rules enforced by the build: warnings are errors, no implicit usings, nullable reference
types and **mandatory XML documentation** for every public member.

## Contributing and license

Contributions are welcome: see [CONTRIBUTING](CONTRIBUTING.md). The code is under the
[MIT License](LICENSE).

## Credits

Original concept: [Paddle Grand Master: The World Circuit](https://github.com/cpzjunior/project-ideas/tree/main/game-concepts/beginner/paddle-grand-master-the-world-circuit), from the [project-ideas](https://github.com/cpzjunior/project-ideas) repository.

Fonts: [Archivo Black](https://github.com/Omnibus-Type/ArchivoBlack) and Anonymous Pro
(Mark Simonson), both under the SIL Open Font License (see `src/PaddleGrandMaster/Content/Fonts`).
Music and sound effects: original, generated by the game's code.
