| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 1. Architettura

Questo capitolo spiega **come è organizzato il codice e perché**. Se hai lavorato con
applicazioni aziendali (DDD, Clean Architecture), molte idee ti sembreranno familiari.
Alcune sono diverse di proposito, perché i giochi hanno altre esigenze.

## La regola principale: il Core non conosce MonoGame

```mermaid
flowchart TD
    Program --> PaddleGame
    PaddleGame -->|crea| Services[GameServices]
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
    subgraph Core [Core: C# puro, senza MonoGame]
        Match
        Scoreboard
        CpuController
        Tournament
        EventBus
    end
```

Tutto ciò che sta in `Core/` è C# puro. Usa `System.Numerics.Vector2`, mai i tipi di
MonoGame. Le frecce puntano solo **verso** il Core, mai verso l'esterno.

Perché è importante:

- **Testabile.** Un'intera partita si gioca dentro un test, in millisecondi, senza aprire
  finestre (`MatchTests.Full_match_against_the_cpu_finishes_with_consistent_events`).
- **Riutilizzabile.** La partita veloce e quella del campionato usano la stessa classe
  `Match`; cambiano solo le `MatchRules`.
- **Portabile.** Se il prossimo gioco della serie userà un altro framework, il Core lo seguirà.

## Cartella per cartella

| Cartella | Cosa contiene | Equivalente aziendale |
|---|---|---|
| `Core/` | Regole della partita, fisica della palla, punteggio, CPU, regole dell'arena, bus di eventi | Dominio |
| `Core/Tournament/` | Fasi, paesi, nomi dei rivali, tabellone, progressi della carriera | Dominio (un altro aggregato) |
| `Scenes/` | Una classe per schermata, più la macchina a stati delle scene | Applicazione / controller |
| `Scenes/Tournament/` | Schermate di profilo, elenco delle fasi, tabellone e trofeo | Applicazione |
| `UI/` | Il componente `Menu`, usato da tutte le schermate | Componenti di interfaccia |
| `Rendering/` | Disegno di forme e testi, temi di colore | Infrastruttura (output) |
| `Input/` | Tastiera, mouse, gamepad, tocco e testo digitato | Infrastruttura (input) |
| `Platform/` | Ciò che cambia tra desktop, browser e Android | Adattatori (porte) |
| `Audio/`, `Audio/Music/` | Effetti e musica sintetizzati dal codice | Infrastruttura |
| `Localization/` | Traduzioni lette da `Content/Lang/*.json` | Infrastruttura |
| `Settings/` | Preferenze e carriera salvate in JSON | Infrastruttura (persistenza) |
| `PaddleGame.cs` | Crea e collega tutto | Composition root (il `Program.cs` di un'API) |

Il gioco ha un unico progetto: i livelli sono separati per cartella e namespace, non per
assembly. Per un gioco di queste dimensioni basta e mantiene la compilazione semplice.

## Un gioco, più piattaforme

`Platform/IGamePlatform.cs` elenca tutto ciò che cambia tra i sistemi: dove vanno i salvataggi,
se il gioco può chiudersi, quali controlli esistono, come si scrive un nome. Le scene fanno
domande ("posso uscire?") e non controllano mai su quale sistema si trovano.

| Progetto | Classe di piattaforma | Salvataggi | Resta fuori |
|---|---|---|---|
| `src/PaddleGrandMaster` | `DesktopPlatform` | File | — |
| `src/PaddleGrandMaster.Web` | `WebPlatform` | `localStorage` del browser | Catture, "Esci" |
| `src/PaddleGrandMaster.Android` | `AndroidPlatform` | File dell'applicazione | Catture, opzioni della finestra |

I progetti web e Android includono i file del progetto desktop, invece di fare riferimento a
una libreria, perché ognuno compila con un pacchetto MonoGame diverso.

I controlli touch seguono la stessa idea: `TouchPaddle` non conosce dispositivi, quindi i test giocano con dita
inventate, e `TouchLayout` dice dov'è ogni cosa, per il disegno e per l'input. Il campo è diviso in due metà,
invece di avere pulsanti piccoli, perché gli occhi restano sulla palla.

## Cosa cambia rispetto a un'applicazione aziendale

| Applicazione aziendale | Questo gioco | Perché |
|---|---|---|
| Le richieste vanno e vengono | Un **ciclo** gira 60 volte al secondo | Il mondo cambia anche se nessuno clicca |
| I/O asincrono ovunque | Tutto è **sincrono** dentro un frame | Il frame deve finire in circa 16 ms, in modo prevedibile |
| Repository, ORM | Un file JSON per oggetto (`JsonFileStore<T>`) | Pochi dati, tutti locali |
| I servizi si chiamano a vicenda | La partita **pubblica eventi**; gli altri reagiscono | Aggiungere una reazione non tocca mai la partita |
| Contenitore di dependency injection | Un **composition root** scritto a mano | Pochi servizi; il collegamento esplicito è più facile da seguire |

### E l'ECS?

Un *Entity Component System* dà il meglio quando ci sono migliaia di oggetti simili
(proiettili, particelle, unità). Qui ci sono due racchette e una o due palle, quindi poche
classi con buoni nomi sono più chiare. Il bus di eventi offre già quasi tutto il
disaccoppiamento, senza la struttura in più. Un prossimo gioco della serie, con molti
oggetti, è un posto migliore per l'ECS.

## Pattern, e dove trovarli

| Pattern | Dove | In una frase |
|---|---|---|
| Macchina a stati | `Scenes/SceneManager.cs`, `Core/Match.cs` (`MatchPhase`) | Uno stato alla volta; le transizioni sono esplicite |
| Observer / bus di eventi | `Core/Events/` | Chi pubblica non conosce chi ascolta |
| Strategy | `IPaddleController`: tastiera, mouse, gamepad, CPU | Stessa interfaccia, comportamenti intercambiabili |
| Composition root | `PaddleGame.LoadContent` | Tutti i servizi vengono creati in un solo punto |
| Value object / record | `MatchRules`, `PaddleCommand`, `SetResult` | Dati immutabili, modificati con `with` |
| Casualità con seme | `Bracket`, test | Stesso seme, stesso risultato: salvataggi e test riproducibili |

## Regole di qualità garantite dalla compilazione

Si trovano in `Directory.Build.props` e `PaddleGrandMaster.csproj`:

- **Gli avvisi sono errori** (`TreatWarningsAsErrors`).
- **Niente implicit usings**: ogni file dichiara ciò che usa.
- **Tipi di riferimento nullable**: il compilatore segnala i possibili `null`.
- **Documentazione XML obbligatoria**: un tipo o membro pubblico senza `/// <summary>` blocca
  la compilazione (avviso `CS1591`). Anche i membri privati sono documentati, per convenzione.

Successivo: [2. La vita di un frame](../02-game-loop/README.it.md)
