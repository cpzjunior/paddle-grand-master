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

## Aggiungere una regola dell'arena

1. Aggiungi un valore a `ArenaModifier` in `Core/ArenaModifier.cs`.
2. Traducilo in `MatchRules` in `ArenaModifiers.Apply`. Se l'effetto richiede un
   comportamento nuovo, crea una regola in `MatchRules` e implementala in `Core/Match.cs`.
3. Aggiungi `modifier.{Nome}` ai file di traduzione. Compare da solo nella schermata della
   partita veloce.
4. Per usarla nel Torneo Universale, inseriscila nell'array `AlienModifiers` in
   `Core/Tournament/Stages.cs` (dal rivale più debole al boss).
5. Scrivi un test in `ModifierTests.cs`.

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

## Pubblicare una release

`scripts/publish.ps1` crea i pacchetti che i giocatori scaricano. Funziona con PowerShell 7
(Windows, Linux o macOS):

1. Cambia la versione in **due** punti: `<Version>` in `PaddleGrandMaster.csproj` e
   `GameInfo.Version` (mostrata nel menu). Lo script si ferma se non coincidono.
2. Esegui `./scripts/publish.ps1` dalla radice del repository. Esegue i test, pubblica una
   build Release autonoma per ogni sistema (il giocatore non ha bisogno di .NET) e comprime
   ciascuna in `artifacts/release/<versione>/`.
3. Crea il tag `v<versione>` su GitHub e allega gli zip alla release.

I sistemi predefiniti sono `win-x64` e `linux-x64`; scegline altri con
`-Runtimes win-x64, linux-x64, osx-arm64`. Le build Release non includono i tasti di debug
(F9/F10). Gli zip creati su Windows perdono il permesso di esecuzione Unix, quindi su Linux
si esegue `chmod +x PaddleGrandMaster` una volta.

Precedente: [2. La vita di un frame](../02-game-loop/README.it.md) · Successivo: [4. Design del campionato](../04-tournament/README.it.md)
