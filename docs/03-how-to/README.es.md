| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 3. Recetas

Guías paso a paso para los cambios más comunes, con los archivos que toca cada una.
Los comentarios del código se mantienen en inglés, como en el resto del proyecto.

## Crear una pantalla (escena)

1. Crea `Scenes/MiEscena.cs` heredando de `Scene`.
2. Construye un `Menu` en el constructor y recibe la escena a la que volver.
3. Implementa `Update` (llamando a `_menu.Update(Input, Services.Audio)`) y `Draw`.
4. Ábrela desde otra escena: `Services.Scenes.Switch(new MiEscena(Services, this));`

```csharp
/// <summary>Example screen with a single button.</summary>
public sealed class MiEscena : Scene
{
    private readonly Menu _menu;

    /// <summary>Builds the menu.</summary>
    public MiEscena(GameServices services, IScene volver)
        : base(services)
    {
        _menu = new Menu { OnBack = () => Services.Scenes.Switch(volver) }
            .Add(new ButtonItem(() => Text.Get("options.back"), () => Services.Scenes.Switch(volver)));
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds) => _menu.Update(Input, Services.Audio);

    /// <inheritdoc />
    public override void Draw(Renderer renderer) => _menu.Draw(renderer);
}
```

## Añadir un texto traducido

1. Añade la clave en **todos** los archivos de `Content/Lang/` (`en`, `pt-BR`, `es`, `it`, `de`).
2. Úsala: `Text.Get("mi.clave")`, o `Text.Format("mi.clave", valor)` para textos con `{0}`.
3. Ejecuta `dotnet test`. Falla si a algún idioma le falta la clave o si algún texto usa un
   carácter que las fuentes no dibujan (solo se incluye Latin-1).
4. Prefiere textos cortos: las filas de menú y los botones tienen un ancho fijo.

## Añadir un idioma

1. Copia `Content/Lang/en.json` a `Content/Lang/{codigo}.json` y traduce los valores.
2. Regístralo en `Localization/LanguageCatalog.cs` (`All` y, si quieres, `FromCulture`).
3. Si el idioma necesita caracteres fuera de Latin-1, añade una `CharacterRegion` a los
   archivos `.spritefont` de `Content/Fonts/` y usa una fuente que los contenga.

## Añadir una opción

1. Crea la propiedad en `Settings/GameSettings.cs` y limita su valor en `Sanitize`.
2. Crea un método en `Scenes/GameServices.cs` que la cambie, la aplique y la guarde.
3. Añade una fila en `Scenes/OptionsScene.cs` (`ChoiceItem`, `SliderItem` o `ButtonItem`).
4. Añade la etiqueta a los archivos de traducción.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261222-075530.png" alt="Opciones"><br><sub>Opciones</sub></td>
</tr>
</table>

## Añadir una regla de arena

1. Añade un valor a `ArenaModifier` en `Core/ArenaModifier.cs`.
2. Tradúcelo a `MatchRules` en `ArenaModifiers.Apply`. Si el efecto necesita un
   comportamiento nuevo, crea una regla en `MatchRules` e impleméntala en `Core/Match.cs`.
3. Añade `modifier.{Nombre}` a los archivos de traducción. Aparece solo en la pantalla de
   partida rápida.
4. Para usarla en el Torneo Universal, ponla en el array `AlienModifiers` de
   `Core/Tournament/Stages.cs` (del rival más débil al jefe).
5. Escribe una prueba en `ModifierTests.cs`.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261222-075533.png" alt="Partida rápida configurable"><br><sub>Partida rápida configurable</sub></td>
<td align="center"><img src="../media/images/screenshot-20261222-075633.png" alt="Regla de la arena: Gravedad fuerte"><br><sub>Regla de la arena: Gravedad fuerte</sub></td>
</tr>
</table>

## Ajustar la dificultad de una etapa

Todo está en `Core/Tournament/Stages.cs`:

- `StageCatalog.Get` define la **física** de cada etapa: velocidad y aceleración de la bola,
  tamaño de las paletas y distancia al centro, número de sets.
- `StageCatalog.Bands` define a los **rivales**: el rango de tiempo de reacción, velocidad,
  error de puntería, predicción del rebote y puntería al borde, del rival más débil al más
  fuerte.

Una buena forma de comprobar un cambio es poner a "jugadores de referencia" de la CPU
(`CpuProfile.Rookie`, `Challenger`, `Master`) a jugar muchas partidas contra los rivales de
la etapa en un pequeño programa de consola, contando las victorias. Así se eligieron los
valores actuales.

## Crear una nueva personalidad de CPU

Crea un `CpuProfile` con otros valores. Por ejemplo, un "muro" que reacciona tarde, pero
casi nunca falla las bolas lentas:

```csharp
var muro = new CpuProfile("wall", ReactionTime: 0.3f, SpeedScale: 1f, AimError: 5f, PredictsBounces: true);
```

## Añadir un efecto de sonido

1. Añade un valor a `SoundCue` en `Audio/AudioService.cs`.
2. Sintetízalo en el constructor de `AudioService` con `ToneGenerator.Generate`.
3. Reprodúcelo donde tenga sentido, normalmente en un handler de evento de la partida:
   `Services.Audio.Play(SoundCue.MiSonido);`

## Cambiar la música

`Audio/Music/MenuTheme.cs` es la partitura: acordes, melodía y batería como listas de notas.
Cambia las notas, ejecuta el juego y escucha. Los `MusicTests` protegen las reglas de
comodidad (nada por encima de Sol5, melodía en la escala pentatónica).

## Capturar pantallas y vídeo

Ambos funcionan en builds Debug y Release. Las capturas van a `Imágenes/Paddle Grand Master/`
y los vídeos a `Vídeos/Paddle Grand Master/`.

- **F2** guarda un PNG de la pantalla virtual de 1280x720, sin las barras negras, sea cual
  sea el tamaño de la ventana.
- **F3** inicia y detiene una grabación MP4 (H.264, 60 fps). Un punto rojo parpadeante
  aparece en la ventana mientras se graba; no sale en el vídeo.

Un mensaje corto en la parte inferior de la ventana confirma que cada captura se guardó, o
explica un fallo (ffmpeg no encontrado, archivo no guardado). Igual que el punto
rojo, se dibuja solo en la ventana y nunca sale en las capturas ni en los vídeos.

La grabación necesita [ffmpeg](https://ffmpeg.org) en el `PATH` (en Windows:
`winget install Gyan.FFmpeg` y vuelve a abrir la terminal). Sin él, F3 no hace nada.

Cómo funciona (`Rendering/FrameCapture.cs`): después de `Renderer.EndFrame`, el frame sigue
en el `RenderTarget2D` del renderer. La captura llama a `SaveAsPng` sobre él; el grabador lo
copia con `GetData` y escribe los píxeles en bruto en la entrada estándar de un proceso
`ffmpeg`, que los codifica. A tener en cuenta:

- El vídeo no tiene sonido: MonoGame no expone la mezcla de audio. Usa OBS Studio cuando un
  tráiler necesite sonido.
- Leer la GPU en cada frame cuesta unos milisegundos, y el juego espera si ffmpeg se
  retrasa. No se pierde ningún frame, pero en una máquina lenta el juego va más lento
  mientras graba.
- Cerrar el juego detiene la grabación y deja igualmente un archivo reproducible.

> **Nota:** los vídeos no tienen sonido. MonoGame no expone la mezcla de audio, así que el grabador del juego (F3) captura solo la imagen.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261222-075527.png" alt="Menú principal"><br><sub>Menú principal</sub></td>
<td align="center"><a href="../media/videos/video-20261222-075735.mp4"><img src="../media/images/screenshot-20261222-075749.png" alt="Cuartos del Circuito Regional"></a><br><sub>▶ Cuartos del Circuito Regional</sub></td>
</tr>
</table>

## Generar las versiones de navegador y Android

Las dos compilan los mismos archivos del juego de escritorio; cada proyecto solo añade un punto
de entrada y una clase de plataforma. No están en la solución, porque necesitan herramientas
extra y el juego de escritorio no.

### Navegador

**Usa:** el proyecto `src/PaddleGrandMaster.Web`, .NET compilado a WebAssembly y una versión preliminar
de MonoGame, la primera con soporte web.

**Instala**, solo una vez (`dotnet-serve` es un pequeño servidor web para probar):

```bash
dotnet workload restore src/PaddleGrandMaster.Web/PaddleGrandMaster.Web.csproj
dotnet tool install -g dotnet-serve
```

**Genera y prueba:**

```bash
dotnet publish src/PaddleGrandMaster.Web -c Release -o artifacts/web
dotnet serve -d artifacts/web/wwwroot -p 8080
```

Abre `http://localhost:8080`. Abrir `index.html` desde el disco no funciona. Para publicar, sube el
contenido de `artifacts/web/wwwroot` a itch.io o GitHub Pages tal cual. Las partidas se guardan en
el navegador del jugador.

### Android

**Usa:** el proyecto `src/PaddleGrandMaster.Android`, el MonoGame estable, el Android SDK y un JDK. Visual
Studio no es necesario.

**Instala**, solo una vez. El segundo comando descarga el Android SDK y el JDK en `C:\android` y
acepta las licencias de Android; los dos últimos le dicen al build dónde están. En Linux y macOS,
cambia las carpetas y define las dos variables en tu shell.

```powershell
dotnet workload install android
dotnet build src/PaddleGrandMaster.Android -t:InstallAndroidDependencies -f net10.0-android "-p:AndroidSdkDirectory=C:\android\sdk" "-p:JavaSdkDirectory=C:\android\jdk" -p:AcceptAndroidSDKLicenses=True
[Environment]::SetEnvironmentVariable('ANDROID_HOME', 'C:\android\sdk', 'User')
[Environment]::SetEnvironmentVariable('JAVA_HOME', 'C:\android\jdk', 'User')
```

Después, abre una terminal nueva. Si usas Visual Studio, su carga de trabajo de desarrollo de .NET
MAUI sustituye este paso.

**Genera y prueba**, con un teléfono conectado (depuración USB activada) o un emulador abierto:

```bash
dotnet build src/PaddleGrandMaster.Android -t:Run
```

Para obtener un `.apk` y copiarlo al teléfono, usa `./scripts/publish.ps1 -Android`
([Publicar una release](#publicar-una-release)).

Para admitir otro sistema, implementa `Platform/IGamePlatform.cs` en un proyecto como estos.

## Publicar una release

`scripts/publish.ps1` genera los paquetes que descargan los jugadores. Funciona con
PowerShell 7.4+ (Windows, Linux o macOS):

1. Cambia la versión en **dos** lugares: `<Version>` en `PaddleGrandMaster.csproj` y
   `GameInfo.Version` (visible en el menú). El script se detiene si no coinciden.
2. Ejecuta `./scripts/publish.ps1` en la raíz del repositorio. Ejecuta las pruebas, publica un
   build Release autocontenido por sistema (el jugador no necesita .NET) y empaqueta cada uno en
   `artifacts/release/<versión>/`.
3. Crea la etiqueta `v<versión>` (por ejemplo `v1.2.0`) en GitHub y adjunta los paquetes a la release.

Por defecto se publican todos los sistemas de escritorio que admite MonoGame: Windows, Linux y
macOS, cada uno en x64 y ARM64. Elige menos con `-Runtimes win-x64, linux-x64`. Los builds
Release no incluyen las teclas de debug (F9/F10). Los paquetes de Windows son `.zip`; los de
Linux y macOS son `.tar.gz`, que conserva el permiso para ejecutar el juego. El build de macOS
no está notarizado por Apple, así que la primera vez el jugador debe autorizarlo en los
ajustes de privacidad y seguridad del sistema.

El script viene de la skill y encuentra solo el proyecto, el nombre y la versión. `-Web` añade
la versión de navegador en `.zip` y `-Android` añade un `.apk`, firmado con la clave de debug
del ordenador que lo genera: el teléfono solo actualiza el juego si el `.apk` nuevo tiene la
misma clave.

Anterior: [2. La vida de un frame](../02-game-loop/README.es.md) · Siguiente: [4. Diseño del campeonato](../04-tournament/README.es.md)
