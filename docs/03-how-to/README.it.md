| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 3. Ricette

Guide passo passo per le modifiche più comuni, con i file coinvolti in ciascuna.
I commenti del codice restano in inglese, come nel resto del progetto.

## Creare una schermata (scena)

1. Crea `Scenes/MiaScena.cs` ereditando da `Scene`.
2. Costruisci un `Menu` nel costruttore e ricevi la scena a cui tornare.
3. Implementa `Update` (chiamando `_menu.Update(Input, Services.Audio)`) e `Draw`.
4. Aprila da un'altra scena: `Services.Scenes.Switch(new MiaScena(Services, this));`

```csharp
/// <summary>Example screen with a single button.</summary>
public sealed class MiaScena : Scene
{
    private readonly Menu _menu;

    /// <summary>Builds the menu.</summary>
    public MiaScena(GameServices services, IScene indietro)
        : base(services)
    {
        _menu = new Menu { OnBack = () => Services.Scenes.Switch(indietro) }
            .Add(new ButtonItem(() => Text.Get("options.back"), () => Services.Scenes.Switch(indietro)));
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds) => _menu.Update(Input, Services.Audio);

    /// <inheritdoc />
    public override void Draw(Renderer renderer) => _menu.Draw(renderer);
}
```

## Aggiungere un testo tradotto

1. Aggiungi la chiave in **tutti** i file di `Content/Lang/` (`en`, `pt-BR`, `es`, `it`, `de`).
2. Usala: `Text.Get("mia.chiave")`, oppure `Text.Format("mia.chiave", valore)` per testi con `{0}`.
3. Esegui `dotnet test`. Fallisce se una lingua non ha la chiave o se un testo usa un
   carattere che i font non disegnano (è incluso solo il Latin-1).
4. Preferisci testi brevi: le righe dei menu e i pulsanti hanno una larghezza fissa.

## Aggiungere una lingua

1. Copia `Content/Lang/en.json` in `Content/Lang/{codice}.json` e traduci i valori.
2. Registrala in `Localization/LanguageCatalog.cs` (`All` e, se vuoi, `FromCulture`).
3. Se la lingua richiede caratteri oltre il Latin-1, aggiungi una `CharacterRegion` ai file
   `.spritefont` di `Content/Fonts/` e usa un font che li contenga.

## Aggiungere un'opzione

1. Crea la proprietà in `Settings/GameSettings.cs` e limitane il valore in `Sanitize`.
2. Crea un metodo in `Scenes/GameServices.cs` che la modifichi, la applichi e la salvi.
3. Aggiungi una riga in `Scenes/OptionsScene.cs` (`ChoiceItem`, `SliderItem` o `ButtonItem`).
4. Aggiungi l'etichetta ai file di traduzione.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261222-075530.png" alt="Opzioni"><br><sub>Opzioni</sub></td>
</tr>
</table>

## Aggiungere una regola dell'arena

1. Aggiungi un valore a `ArenaModifier` in `Core/ArenaModifier.cs`.
2. Traducilo in `MatchRules` in `ArenaModifiers.Apply`. Se l'effetto richiede un
   comportamento nuovo, crea una regola in `MatchRules` e implementala in `Core/Match.cs`.
3. Aggiungi `modifier.{Nome}` ai file di traduzione. Compare da solo nella schermata della
   partita veloce.
4. Per usarla nel Torneo Universale, inseriscila nell'array `AlienModifiers` in
   `Core/Tournament/Stages.cs` (dal rivale più debole al boss).
5. Scrivi un test in `ModifierTests.cs`.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261222-075533.png" alt="Partita rapida personalizzabile"><br><sub>Partita rapida personalizzabile</sub></td>
<td align="center"><img src="../media/images/screenshot-20261222-075633.png" alt="Regola dell'arena: Gravità forte"><br><sub>Regola dell'arena: Gravità forte</sub></td>
</tr>
</table>

## Regolare la difficoltà di una fase

Tutto si trova in `Core/Tournament/Stages.cs`:

- `StageCatalog.Get` definisce la **fisica** di ogni fase: velocità e accelerazione della
  palla, dimensione delle racchette e distanza dal centro, numero di set.
- `StageCatalog.Bands` definisce i **rivali**: l'intervallo di tempo di reazione, velocità,
  errore di mira, previsione del rimbalzo e mira sul bordo, dal rivale più debole al più forte.

Un buon modo per verificare una modifica è far giocare a "giocatori di riferimento" della
CPU (`CpuProfile.Rookie`, `Challenger`, `Master`) molte partite contro i rivali della fase in
un piccolo programma da console, contando le vittorie. I valori attuali sono stati scelti così.

## Creare una nuova personalità della CPU

Crea un `CpuProfile` con altri valori. Per esempio, un "muro" che reagisce tardi ma quasi
non sbaglia le palle lente:

```csharp
var muro = new CpuProfile("wall", ReactionTime: 0.3f, SpeedScale: 1f, AimError: 5f, PredictsBounces: true);
```

## Aggiungere un effetto sonoro

1. Aggiungi un valore a `SoundCue` in `Audio/AudioService.cs`.
2. Sintetizzalo nel costruttore di `AudioService` con `ToneGenerator.Generate`.
3. Riproducilo dove ha senso, di solito in un handler di evento della partita:
   `Services.Audio.Play(SoundCue.MioSuono);`

## Cambiare la musica

`Audio/Music/MenuTheme.cs` è lo spartito: accordi, melodia e batteria come liste di note.
Cambia le note, avvia il gioco e ascolta. I `MusicTests` proteggono le regole di comfort
(niente sopra il Sol5, melodia sulla scala pentatonica).

## Catturare screenshot e video

Entrambi funzionano nelle build Debug e Release. Gli screenshot vanno in `Immagini/Paddle Grand Master/`
e i video in `Video/Paddle Grand Master/`.

- **F2** salva un PNG dello schermo virtuale 1280x720, senza le bande nere, qualunque sia la
  dimensione della finestra.
- **F3** avvia e ferma una registrazione MP4 (H.264, 60 fps). Un punto rosso lampeggiante
  appare sulla finestra durante la registrazione; non finisce nel video.

Un breve messaggio in fondo alla finestra conferma che ogni cattura è stata salvata, o
spiega un errore (ffmpeg non trovato, file non salvato). Come il punto rosso, viene disegnato
solo sulla finestra e non compare mai negli screenshot o nei video.

La registrazione richiede [ffmpeg](https://ffmpeg.org) nel `PATH` (su Windows:
`winget install Gyan.FFmpeg`, poi riapri il terminale). Senza, F3 non fa nulla.

Come funziona (`Rendering/FrameCapture.cs`): dopo `Renderer.EndFrame`, il frame resta nel
`RenderTarget2D` del renderer. Lo screenshot chiama `SaveAsPng` su di esso; il registratore
lo copia con `GetData` e scrive i pixel grezzi sullo standard input di un processo `ffmpeg`,
che li codifica. Da sapere:

- Il video è muto: MonoGame non espone il mix audio. Usa OBS Studio quando un trailer ha
  bisogno del suono.
- Leggere la GPU a ogni frame costa qualche millisecondo, e il gioco aspetta se ffmpeg resta
  indietro. Nessun frame va perso, ma su una macchina lenta il gioco rallenta durante la
  registrazione.
- Chiudere il gioco ferma la registrazione e lascia comunque un file riproducibile.

> **Nota:** i video non hanno audio. MonoGame non espone il mix audio, quindi il registratore del gioco (F3) cattura solo l'immagine.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261222-075527.png" alt="Menu principale"><br><sub>Menu principale</sub></td>
<td align="center"><a href="../media/videos/video-20261222-075735.mp4"><img src="../media/images/screenshot-20261222-075749.png" alt="Quarti del Circuito Regionale"></a><br><sub>▶ Quarti del Circuito Regionale</sub></td>
</tr>
</table>

## Generare le versioni browser e Android

Entrambe compilano gli stessi file del gioco desktop; ogni progetto aggiunge solo un punto di
ingresso e una classe di piattaforma. Non sono nella solution, perché richiedono strumenti
extra e il gioco desktop no.

### Browser

**Usa:** il progetto `src/PaddleGrandMaster.Web`, .NET compilato in WebAssembly e un'anteprima di
MonoGame, la prima con supporto web.

**Installa**, una sola volta (`dotnet-serve` è un piccolo server web per le prove):

```bash
dotnet workload restore src/PaddleGrandMaster.Web/PaddleGrandMaster.Web.csproj
dotnet tool install -g dotnet-serve
```

**Genera e prova:**

```bash
dotnet publish src/PaddleGrandMaster.Web -c Release -o artifacts/web
dotnet serve -d artifacts/web/wwwroot -p 8080
```

Apri `http://localhost:8080`. Aprire `index.html` dal disco non funziona. Per pubblicare, carica il
contenuto di `artifacts/web/wwwroot` su itch.io o GitHub Pages così com'è. I salvataggi restano nel
browser del giocatore.

### Android

**Usa:** il progetto `src/PaddleGrandMaster.Android`, il MonoGame stabile, l'Android SDK e un JDK. Visual
Studio non è necessario.

**Installa**, una sola volta. Il secondo comando scarica l'Android SDK e il JDK in `C:\android` e
accetta le licenze di Android; gli ultimi due dicono al build dove si trovano. Su Linux e macOS,
cambia le cartelle e definisci le due variabili nella tua shell.

```powershell
dotnet workload install android
dotnet build src/PaddleGrandMaster.Android -t:InstallAndroidDependencies -f net10.0-android "-p:AndroidSdkDirectory=C:\android\sdk" "-p:JavaSdkDirectory=C:\android\jdk" -p:AcceptAndroidSDKLicenses=True
[Environment]::SetEnvironmentVariable('ANDROID_HOME', 'C:\android\sdk', 'User')
[Environment]::SetEnvironmentVariable('JAVA_HOME', 'C:\android\jdk', 'User')
```

Poi apri un nuovo terminale. Se usi Visual Studio, il suo carico di lavoro per lo sviluppo .NET MAUI
sostituisce questo passo.

**Genera e prova**, con un telefono collegato (debug USB attivo) o un emulatore aperto:

```bash
dotnet build src/PaddleGrandMaster.Android -t:Run
```

Per avere un `.apk` da copiare sul telefono, usa `./scripts/publish.ps1 -Android`
([Pubblicare una release](#pubblicare-una-release)).

Per supportare un altro sistema, implementa `Platform/IGamePlatform.cs` in un progetto come
questi.

## Pubblicare una release

`scripts/publish.ps1` crea i pacchetti che i giocatori scaricano. Funziona con PowerShell 7.4+
(Windows, Linux o macOS):

1. Cambia la versione in **due** punti: `<Version>` in `PaddleGrandMaster.csproj` e
   `GameInfo.Version` (mostrata nel menu). Lo script si ferma se non coincidono.
2. Esegui `./scripts/publish.ps1` dalla radice del repository. Esegue i test, pubblica una
   build Release autonoma per ogni sistema (il giocatore non ha bisogno di .NET) e crea
   un pacchetto per ciascuna in `artifacts/release/<versione>/`.
3. Crea il tag `v<versione>` (per esempio `v1.2.0`) su GitHub e allega i pacchetti alla release.

Per impostazione predefinita si pubblicano tutti i sistemi desktop supportati da MonoGame:
Windows, Linux e macOS, ciascuno in x64 e ARM64. Scegline meno con
`-Runtimes win-x64, linux-x64`. Le build Release non includono i tasti di debug (F9/F10). I
pacchetti per Windows sono `.zip`; quelli per Linux e macOS sono `.tar.gz`, che conserva il
permesso di eseguire il gioco. La build per macOS non è autenticata da Apple, quindi al primo
avvio il giocatore deve autorizzarla nelle impostazioni di privacy e sicurezza del sistema.

Lo script viene dalla skill e trova da solo il progetto, il nome e la versione. `-Web`
aggiunge la versione browser in `.zip` e `-Android` aggiunge un `.apk`, firmato con la chiave
di debug del computer che lo genera: il telefono aggiorna il gioco solo se il nuovo `.apk` ha
la stessa chiave.

Precedente: [2. La vita di un frame](../02-game-loop/README.it.md) · Successivo: [4. Design del campionato](../04-tournament/README.it.md)
