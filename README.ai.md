# AI Index

Machine-oriented semantic index for retrieval agents.

## About the Project

Paddle Grand Master is a Pong-inspired single-player arcade game written in C# with MonoGame (DesktopGL, .NET 10). It is a didactic game built with the skill create-didactic-monogame (https://github.com/cpzjunior/skills/tree/main/game-development/create-didactic-monogame), so its code is fully documented and its documentation explains design decisions, not only usage.

The game has a four-stage tournament (Regional, National, World, Universal) with fictional CPU rivals, a customizable quick match, options for language, audio, controls, display and color themes, and sound effects and menu music synthesized in code instead of audio files.

The game implements the concept "Paddle Grand Master: The World Circuit" from the project-ideas repository: https://github.com/cpzjunior/project-ideas/tree/main/game-concepts/beginner/paddle-grand-master-the-world-circuit

## Project Facts

* Build and run: `dotnet run --project src/PaddleGrandMaster`. Tests: `dotnet test`.
* Solution: `PaddleGrandMaster.sln` with one game project (`src/PaddleGrandMaster`) and one xUnit project (`tests/PaddleGrandMaster.Tests`).
* Shared build rules in `Directory.Build.props`: net10.0, nullable enabled, implicit usings disabled, warnings as errors. The game project also generates XML documentation, so every public member needs a `/// <summary>` (CS1591).
* Layer rule: `Core/` is pure C# (System.Numerics) and never references MonoGame. Other folders (Scenes, UI, Rendering, Input, Audio, Localization, Settings) may depend on Core.
* Code, comments and XML documentation are written in English. Human documentation exists in en, es, it and pt-BR, following the `README.{locale}.md` naming pattern.
* Game texts live in `src/PaddleGrandMaster/Content/Lang/{en,pt-BR,es,it,de}.json`; every language must have the same keys and only Latin-1 characters (enforced by tests).
* Debug builds enable F9 (win match) and F10 (lose match) for testing the tournament.
* F2 saves a PNG screenshot and F3 starts and stops an MP4 recording (needs ffmpeg on the PATH), in Debug and Release builds; see `docs/03-how-to`.
* Media: in-game screenshots (PNG, 1280x720) in `docs/media/images/` and gameplay videos (MP4, H.264, 1280x720, 60 fps) in `docs/media/videos/`, shown in the README and chapters 2 to 4. The UI in them is in English. Screenshot 20261222-075749 is a still extracted from a video. The videos have no audio track: MonoGame does not expose the mixed audio output, so the recorder captures only frames.
* Boost mechanic: returns charge a per-side meter (`MatchRules.BoostPerHit`, more for edge hits); a full meter can be armed (`PaddleCommand.UseBoost`) so the next return is `BoostSpeedMultiplier` times faster for one crossing. CPU profiles use it when `UsesBoost` is true (not Rookie, not Regional rivals). Touch: a finger on the left half moves the paddle, a tap on the right half arms the boost, pause button at the top (`Input/TouchPaddle.cs`).
* Platforms: desktop (`src/PaddleGrandMaster`), browser (`src/PaddleGrandMaster.Web`) and Android (`src/PaddleGrandMaster.Android`) share the source files; differences are behind `Platform/IGamePlatform.cs`. The last two are not in the solution and need .NET workloads. With touch, menus draw a directional pad, a confirm and a back button (`Rendering/TouchLayout.cs`, `UI/Menu.cs`) and a tap only selects a row; a second tap activates it. `IGamePlatform.Quit` closes the game (Android asks first and ends its process, because MonoGame's `Exit` only sends it to the background).
* Releases: `scripts/publish.ps1` (PowerShell 7.4+) checks that the csproj `<Version>` matches `GameInfo.Version`, runs the tests and writes one self-contained package per runtime (Windows `.zip`, Linux and macOS `.tar.gz`, each x64 and ARM64) to `artifacts/release/<version>/`.
* License: MIT (`LICENSE`). Contribution rules for agents: `CONTRIBUTING.ai.md`; for humans: `CONTRIBUTING.md` and its locales.

## Content Index

Each entry provides:

* `slug`: canonical chapter identifier.
* `topics`: semantic retrieval terms.
* `thesis`: the chapter's central idea in compressed form.
* `source`: path to the chapter's AI representation.

Open the chapter `README.ai.md` for deeper semantic context.

---

PGM-01 slug: architecture topics: game-architecture, monogame, csharp, clean-architecture, ddd-comparison, layering, pure-core, dependency-rule, composition-root, event-bus, observer-pattern, strategy-pattern, state-machine, records, seeded-randomness, ecs-tradeoffs, build-rules, xml-documentation thesis: the game separates pure rules (Core, no MonoGame) from presentation and infrastructure by folder inside a single project; dependencies only point into Core, which makes rules testable and reusable; business-application ideas apply (domain, composition root, value objects) but games favor a synchronous frame loop, events between systems and plain JSON persistence; ECS is deliberately not used for so few entities.
source: docs/01-architecture/README.ai.md

PGM-02 slug: game-loop topics: game-loop, frame, fixed-timestep, determinism, update-draw, input-snapshots, edge-detection, scene-manager, deferred-scene-switch, match-update, paddle-commands, swept-collision, tunneling, virtual-resolution, letterboxing thesis: each frame reads input, updates the active scene and draws it on a fixed 1280x720 virtual screen scaled to the window; a fixed 1/60 s step makes physics deterministic; input keeps two snapshots to detect presses; scene switches are deferred; collisions are swept so fast balls cannot pass through paddles.
source: docs/02-game-loop/README.ai.md

PGM-03 slug: how-to topics: recipes, add-scene, add-translation, add-language, add-option, arena-modifier, difficulty-tuning, cpu-profile, sound-effect, music-editing, localization, latin-1-fonts thesis: common changes follow short, file-specific recipes; tests guard translations and fonts; difficulty lives in StageCatalog (physics per stage and skill bands for rivals) and is best validated by simulating CPU reference players.
source: docs/03-how-to/README.ai.md

PGM-04 slug: tournament topics: tournament-design, stages, difficulty-progression, beginner-stage, altered-physics, arena-modifiers, rivals, procedural-names, cpu-profiles, rating, bracket, seeding, single-elimination, trophy-ceremony, debug-mode, force-win, seed-based-save, career-reset thesis: four stages form a difficulty curve where both rivals and physics change, ending with alien rivals under altered physics; brackets of 8 seed the player first; CPU-vs-CPU results come from ratings; saves store only seed and wins because the bracket is deterministic; debug keys force results through the normal flow.
source: docs/04-tournament/README.ai.md

PGM-05 slug: audio topics: procedural-audio, sound-synthesis, oscillators, square-wave, triangle-wave, envelope, pcm-16-bit, chiptune, music-composition, pentatonic-scale, low-pass-filter, looping, fades, listening-comfort thesis: all sounds and the menu music are synthesized at startup from code; effects use oscillators and envelopes; the music is a note-based score rendered by a tiny synthesizer, constrained to a pentatonic melody, no pitch above G5 and soft timbres so it stays pleasant for hours.
source: docs/05-audio/README.ai.md
