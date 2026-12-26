| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 3. How-to recipes

Step-by-step guides for the most common changes, with the files each one touches.
Code comments stay in English, like the rest of the project.

## Add a screen (scene)

1. Create `Scenes/MyScene.cs`, deriving from `Scene`.
2. Build a `Menu` in the constructor and receive the scene to return to.
3. Implement `Update` (calling `_menu.Update(Input, Services.Audio)`) and `Draw`.
4. Open it from another scene: `Services.Scenes.Switch(new MyScene(Services, this));`

```csharp
/// <summary>Example screen with a single button.</summary>
public sealed class MyScene : Scene
{
    private readonly Menu _menu;

    /// <summary>Builds the menu.</summary>
    public MyScene(GameServices services, IScene back)
        : base(services)
    {
        _menu = new Menu { OnBack = () => Services.Scenes.Switch(back) }
            .Add(new ButtonItem(() => Text.Get("options.back"), () => Services.Scenes.Switch(back)));
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds) => _menu.Update(Input, Services.Audio);

    /// <inheritdoc />
    public override void Draw(Renderer renderer) => _menu.Draw(renderer);
}
```

## Add a translated text

1. Add the key to **every** file in `Content/Lang/` (`en`, `pt-BR`, `es`, `it`, `de`).
2. Use it: `Text.Get("my.key")`, or `Text.Format("my.key", value)` for `{0}` placeholders.
3. Run `dotnet test`. It fails if a language misses a key or if a text uses a character the
   fonts cannot draw (only Latin-1 is included).
4. Keep texts short: menu rows and buttons have a fixed width.

## Add a language

1. Copy `Content/Lang/en.json` to `Content/Lang/{code}.json` and translate the values.
2. Register it in `Localization/LanguageCatalog.cs` (`All` and, optionally, `FromCulture`).
3. If the language needs characters beyond Latin-1, add a `CharacterRegion` to the
   `.spritefont` files in `Content/Fonts/` and use a font that contains them.

## Add an option

1. Add the property to `Settings/GameSettings.cs` and clamp it in `Sanitize`.
2. Add a method to `Scenes/GameServices.cs` that changes, applies and saves it.
3. Add a row to `Scenes/OptionsScene.cs` (`ChoiceItem`, `SliderItem` or `ButtonItem`).
4. Add the label to the translation files.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261222-075530.png" alt="Options"><br><sub>Options</sub></td>
</tr>
</table>

## Add an arena modifier

1. Add a value to `ArenaModifier` in `Core/ArenaModifier.cs`.
2. Translate it into `MatchRules` in `ArenaModifiers.Apply`. If the effect needs new
   behavior, add a rule to `MatchRules` and implement it in `Core/Match.cs`.
3. Add `modifier.{Name}` to the translation files. It appears automatically on the quick
   match screen.
4. To use it in the Universal Tournament, put it in the `AlienModifiers` array in
   `Core/Tournament/Stages.cs` (weakest rival first, boss last).
5. Write a test in `ModifierTests.cs`.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261222-075533.png" alt="Customizable quick match"><br><sub>Customizable quick match</sub></td>
<td align="center"><img src="../media/images/screenshot-20261222-075633.png" alt="Arena rule: Strong gravity"><br><sub>Arena rule: Strong gravity</sub></td>
</tr>
</table>

## Tune the difficulty of a stage

Everything lives in `Core/Tournament/Stages.cs`:

- `StageCatalog.Get` defines the **physics** of each stage: ball speed and acceleration,
  paddle size and distance from the center, number of sets.
- `StageCatalog.Bands` defines the **rivals**: the range of reaction time, speed, aim
  error, bounce prediction and edge aiming, from the weakest to the strongest rival.

A good way to check a change is to let CPU "reference players" (`CpuProfile.Rookie`,
`Challenger`, `Master`) play many matches against the stage's rivals in a small console
program, and count the wins. That is how the current values were chosen.

## Create a new CPU personality

Create a `CpuProfile` with other values. For example, a "wall" that reacts late but rarely
misses slow balls:

```csharp
var wall = new CpuProfile("wall", ReactionTime: 0.3f, SpeedScale: 1f, AimError: 5f, PredictsBounces: true);
```

## Add a sound effect

1. Add a value to `SoundCue` in `Audio/AudioService.cs`.
2. Synthesize it in the `AudioService` constructor with `ToneGenerator.Generate`.
3. Play it where it makes sense, usually in a match event handler:
   `Services.Audio.Play(SoundCue.MyCue);`

## Change the music

`Audio/Music/MenuTheme.cs` is the score: chords, melody and drums as lists of notes. Change
the notes, run the game and listen. `MusicTests` protect the comfort rules (nothing above
G5, melody on the pentatonic scale).

## Capture screenshots and video

Both work in Debug and Release builds. Screenshots go to `Pictures/Paddle Grand Master/` and
videos to `Videos/Paddle Grand Master/`.

- **F2** saves a PNG of the 1280x720 virtual screen, without the letterbox bars, whatever
  the window size.
- **F3** starts and stops an MP4 recording (H.264, 60 fps). A blinking red dot shows on the
  window while recording; it is not in the video.

A short message at the bottom of the window confirms that each capture was saved, or
explains a failure (ffmpeg not found, file not saved). Like the red dot, it is drawn on the
window only and never appears in screenshots or videos.

Recording needs [ffmpeg](https://ffmpeg.org) on the `PATH` (on Windows:
`winget install Gyan.FFmpeg`, then reopen the terminal). Without it, F3 does nothing.

How it works (`Rendering/FrameCapture.cs`): after `Renderer.EndFrame`, the frame still sits
in the renderer's `RenderTarget2D`. The screenshot calls `SaveAsPng` on it; the recorder
copies it with `GetData` and writes the raw pixels to the standard input of an `ffmpeg`
process, which encodes them. Things to know:

- The video is silent: MonoGame does not expose the mixed audio. Use OBS Studio when a
  trailer needs sound.
- Reading the GPU every frame costs a few milliseconds, and the game waits if ffmpeg falls
  behind. Frames are never dropped, but a slow machine plays slower while recording.
- Closing the game stops the recording and still leaves a playable file.

> **Note:** the videos have no sound. MonoGame does not expose the mixed audio output, so the game's recorder (F3) captures only the picture.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261222-075527.png" alt="Main menu"><br><sub>Main menu</sub></td>
<td align="center"><a href="../media/videos/video-20261222-075735.mp4"><img src="../media/images/screenshot-20261222-075749.png" alt="Regional Circuit quarterfinal"></a><br><sub>▶ Regional Circuit quarterfinal</sub></td>
</tr>
</table>

## Build the browser and Android versions

Both compile the same source files as the desktop game; each project only adds an entry point
and one platform class. They are not in the solution, because they need extra tools and the
desktop game does not.

### Browser

**Uses:** the project `src/PaddleGrandMaster.Web`, .NET compiled to WebAssembly, and a preview of
MonoGame, the first with web support.

**Install**, only once (`dotnet-serve` is a small web server for testing):

```bash
dotnet workload restore src/PaddleGrandMaster.Web/PaddleGrandMaster.Web.csproj
dotnet tool install -g dotnet-serve
```

**Build and test:**

```bash
dotnet publish src/PaddleGrandMaster.Web -c Release -o artifacts/web
dotnet serve -d artifacts/web/wwwroot -p 8080
```

Open `http://localhost:8080`. Opening `index.html` from the disk does not work. To publish, send
the content of `artifacts/web/wwwroot` to itch.io or GitHub Pages as it is. Saves stay in the
player's browser.

### Android

**Uses:** the project `src/PaddleGrandMaster.Android`, the stable MonoGame, the Android SDK and a JDK.
Visual Studio is not required.

**Install**, only once. The second command downloads the Android SDK and the JDK to `C:\android`
and accepts the Android licenses; the last two tell the build where they are. On Linux and macOS,
change the folders and set the two variables in your shell.

```powershell
dotnet workload install android
dotnet build src/PaddleGrandMaster.Android -t:InstallAndroidDependencies -f net10.0-android "-p:AndroidSdkDirectory=C:\android\sdk" "-p:JavaSdkDirectory=C:\android\jdk" -p:AcceptAndroidSDKLicenses=True
[Environment]::SetEnvironmentVariable('ANDROID_HOME', 'C:\android\sdk', 'User')
[Environment]::SetEnvironmentVariable('JAVA_HOME', 'C:\android\jdk', 'User')
```

Open a new terminal afterwards. If you use Visual Studio, its ".NET Multi-platform App UI
development" workload replaces this step.

**Build and test**, with a phone connected (USB debugging on) or an emulator open:

```bash
dotnet build src/PaddleGrandMaster.Android -t:Run
```

To get an `.apk` to copy to the phone, use `./scripts/publish.ps1 -Android`
([Publish a release](#publish-a-release)).

To support another system, implement `Platform/IGamePlatform.cs` in a new project like these.

## Publish a release

`scripts/publish.ps1` builds the packages players download. It runs on PowerShell 7.4+
(Windows, Linux or macOS):

1. Change the version in **two** places: `<Version>` in `PaddleGrandMaster.csproj` and
   `GameInfo.Version` (shown on the menu). The script stops if they disagree.
2. Run `./scripts/publish.ps1` from the repository root. It runs the tests, publishes a
   self-contained Release build per system (players do not need .NET) and packs each one into
   `artifacts/release/<version>/`.
3. Create the `v<version>` tag (for example `v1.2.0`) on GitHub and attach the packages to the release.

The default is every desktop system MonoGame supports: Windows, Linux and macOS, each for x64
and ARM64. Choose fewer with `-Runtimes win-x64, linux-x64`. Release builds do not include the
debug keys (F9/F10). Windows packages are `.zip`; Linux and macOS ones are `.tar.gz`, which
keeps the permission to run the game. The macOS build is not notarized by Apple, so on the
first launch the player has to allow it in the system's privacy and security settings.

The script comes from the skill and finds the project, the name and the version by itself.
`-Web` adds the browser version as a `.zip` and `-Android` adds an `.apk`, signed with the
debug key of the computer that builds it: a phone only updates the game if the new `.apk` has
the same key.

Previous: [2. The life of a frame](../02-game-loop/README.md) · Next: [4. Tournament design](../04-tournament/README.md)
