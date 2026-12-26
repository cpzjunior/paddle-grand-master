| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 1. Architecture

This chapter explains **how the code is organized and why**. If you have worked with
business applications (DDD, Clean Architecture), many ideas will feel familiar. A few are
deliberately different, because games have other needs.

## The one rule: Core does not know MonoGame

```mermaid
flowchart TD
    Program --> PaddleGame
    PaddleGame -->|creates| Services[GameServices]
    PaddleGame --> Scenes
    Scenes --> UI
    Scenes --> Rendering
    Scenes --> Input
    Scenes --> Audio
    Scenes --> Localization
    Scenes --> Settings
    Scenes --> Core
    Input --> Core
    Settings --> Core
    subgraph Core [Core: pure C#, no MonoGame]
        Match
        Scoreboard
        CpuController
        Tournament
        EventBus
    end
```

Everything in `Core/` is plain C#. It uses `System.Numerics.Vector2`, never MonoGame's
types. The arrows only point **into** Core, never out of it.

Why it matters:

- **Testable.** A whole match can be played inside a unit test, in milliseconds, without
  opening a window (`MatchTests.Full_match_against_the_cpu_finishes_with_consistent_events`).
- **Reusable.** Quick matches and tournament matches use the same `Match` class; only the
  `MatchRules` change.
- **Portable.** If the next game of the series uses another framework, Core comes along.

## Folder by folder

| Folder | What lives there | Business-app equivalent |
|---|---|---|
| `Core/` | Match rules, ball physics, scoring, CPU, arena modifiers, event bus | Domain |
| `Core/Tournament/` | Stages, countries, rival names, bracket, career progress | Domain (another aggregate) |
| `Scenes/` | One class per screen, plus the scene state machine | Application / controllers |
| `Scenes/Tournament/` | Profile, stage list, bracket and trophy screens | Application |
| `UI/` | The `Menu` widget used by every screen | UI components |
| `Rendering/` | Drawing primitives and text, color themes | Infrastructure (output) |
| `Input/` | Keyboard, mouse, gamepad, touch and typed text | Infrastructure (input) |
| `Platform/` | What changes between desktop, browser and Android | Adapters (ports) |
| `Audio/`, `Audio/Music/` | Sound effects and music synthesized in code | Infrastructure |
| `Localization/` | Translations loaded from `Content/Lang/*.json` | Infrastructure |
| `Settings/` | Preferences and career saved as JSON | Infrastructure (persistence) |
| `PaddleGame.cs` | Creates and wires everything | Composition root (`Program.cs` of an API) |

There is a single game project: layers are separated by folder and namespace, not by
assembly. That is enough for a game this size and keeps the build simple.

## One game, several platforms

`Platform/IGamePlatform.cs` lists everything that changes between systems: where the saves go,
whether the game can quit, whether it runs in a window, which controls exist.
Scenes ask it questions ("can I quit?") and never check which system they run on.

| Project | Platform class | Saves | Left out |
|---|---|---|---|
| `src/PaddleGrandMaster` | `DesktopPlatform` | Files | — |
| `src/PaddleGrandMaster.Web` | `WebPlatform` | The browser's `localStorage` | Captures, "Quit" |
| `src/PaddleGrandMaster.Android` | `AndroidPlatform` | Files of the app | Captures, window options |

The web and Android projects include the source files of the desktop project, instead of
referencing a library, because each one compiles against a different MonoGame package.

The touch controls follow the same idea: `TouchPaddle` knows nothing about devices, so tests can play with
invented fingers, and `TouchLayout` says where each thing is for both the drawing and the input. The court
is split in two halves instead of having small buttons, because the eyes stay on the ball.

## What is different from a business application

| Business application | This game | Why |
|---|---|---|
| Requests come and go | A **loop** runs 60 times per second | The world changes even when nobody clicks |
| Async I/O everywhere | Everything is **synchronous** inside a frame | A frame must finish in about 16 ms, predictably |
| Repositories, ORMs | One JSON file per object (`JsonFileStore<T>`) | Tiny, local data |
| Services call each other | The match **publishes events**; others react | Adding a reaction never touches the match |
| Dependency injection container | A hand-written **composition root** | Few services; explicit wiring is easier to follow |

### And what about ECS?

An *Entity Component System* shines when there are thousands of similar objects
(bullets, particles, units). Here there are two paddles and one or two balls, so a few
well-named classes are clearer. The event bus gives most of the decoupling without the
extra machinery. A later game of the series with many objects is a better place for ECS.

## Patterns, and where to find them

| Pattern | Where | In one sentence |
|---|---|---|
| State machine | `Scenes/SceneManager.cs`, `Core/Match.cs` (`MatchPhase`) | One state at a time; transitions are explicit |
| Observer / event bus | `Core/Events/` | Publishers don't know their listeners |
| Strategy | `IPaddleController`: keyboard, mouse, gamepad, CPU | Same interface, interchangeable behaviors |
| Composition root | `PaddleGame.LoadContent` | All services are created in one place |
| Value objects / records | `MatchRules`, `PaddleCommand`, `SetResult` | Immutable data, changed with `with` |
| Seeded randomness | `Bracket`, tests | Same seed, same result: saves and tests are reproducible |

## Quality rules enforced by the build

They live in `Directory.Build.props` and `PaddleGrandMaster.csproj`:

- **Warnings are errors** (`TreatWarningsAsErrors`).
- **No implicit usings**: every file lists what it uses.
- **Nullable reference types**: the compiler flags possible `null`s.
- **Mandatory XML documentation**: a public type or member without `/// <summary>` breaks
  the build (warning `CS1591`). Private members are documented too, by convention.

Next: [2. The life of a frame](../02-game-loop/README.md)
