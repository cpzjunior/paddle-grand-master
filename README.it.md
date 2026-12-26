| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# Paddle Grand Master: The World Circuit

Gioco arcade per un giocatore ispirato a Pong, realizzato con MonoGame (C#/.NET). Sali dal
Circuito Regionale al Torneo Universale affrontando rivali controllati dalla CPU, ognuno con
il suo stile, oppure crea una partita veloce come preferisci.

È anche un **gioco didattico**, realizzato con la skill
[create-didactic-monogame](https://github.com/cpzjunior/skills/tree/main/game-development/create-didactic-monogame): il codice è interamente
documentato e la [documentazione](#impara-dal-codice) spiega come e perché è costruito così.

## Cosa offre il gioco

- **Campionato:** Regionale (principiante) → Nazionale → Mondiale → Universale. Tabelloni da
  8, rivali immaginari con nome, paese e stile di gioco. Ogni fase cambia la fisica, non
  solo i rivali; il Torneo Universale porta gravità, racchette che si accorciano e doppia
  palla. Una cerimonia con trofeo celebra ogni titolo.
- **Partita veloce:** punti per set, numero di set, vantaggio di 2 punti, dimensione e
  distanza delle racchette dal centro, velocità e accelerazione della palla, difficoltà
  della CPU e regole speciali (gravità forte, doppia palla, racchette ridotte, caos cosmico).
- **Opzioni:** 5 lingue (English, Português, Español, Italiano, Deutsch); volume generale,
  della musica e degli effetti; tastiera, mouse o gamepad; schermo intero; 4 temi di colore;
  colore della racchetta; e un interruttore per gli effetti di movimento.
- **Nessun file audio:** effetti e musica del menu sono sintetizzati dal codice.

## Screenshot

> Le catture mostrano il gioco in inglese; cambia la lingua in **Opzioni**.

<table>
<tr>
<td align="center"><img src="docs/media/images/screenshot-20261222-075527.png" alt="Menu principale"><br><sub>Menu principale</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261222-075538.png" alt="Partita"><br><sub>Partita</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261222-075558.png" alt="Palla con boost"><br><sub>Palla con boost</sub></td>
</tr>
<tr>
<td align="center"><img src="docs/media/images/screenshot-20261222-075655.png" alt="Schermata del campionato"><br><sub>Schermata del campionato</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261222-075658.png" alt="Tabellone del Circuito Regionale"><br><sub>Tabellone del Circuito Regionale</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261222-075633.png" alt="Regola dell'arena: Gravità forte"><br><sub>Regola dell'arena: Gravità forte</sub></td>
</tr>
</table>

## Video

> **Nota:** i video non hanno audio. MonoGame non espone il mix audio, quindi il registratore del gioco (F3) cattura solo l'immagine.

Clicca su un'immagine per aprire il video.

<table>
<tr>
<td align="center"><a href="docs/media/videos/video-20261222-075735.mp4"><img src="docs/media/images/screenshot-20261222-075749.png" alt="Quarti del Circuito Regionale"></a><br><sub>▶ Quarti del Circuito Regionale</sub></td>
<td align="center"><a href="docs/media/videos/video-20261222-075951.mp4"><img src="docs/media/images/screenshot-20261222-075617.png" alt="Doppia palla"></a><br><sub>▶ Doppia palla</sub></td>
<td align="center"><a href="docs/media/videos/video-20261222-075824.mp4"><img src="docs/media/images/screenshot-20261222-075538.png" alt="Racchette ridotte"></a><br><sub>▶ Racchette ridotte</sub></td>
</tr>
</table>

## Requisiti

Il gioco desktop richiede solo il [.NET 10 SDK](https://dotnet.microsoft.com/download). Le altre
versioni sono facoltative:

| Versione | Progetto | MonoGame | Cosa installare oltre a .NET |
|---|---|---|---|
| Desktop (Windows, Linux, macOS) | `src/PaddleGrandMaster` | DesktopGL 3.8.6.1 | Niente |
| Browser | `src/PaddleGrandMaster.Web` | WebGL2 3.8.7-preview.1 (un'anteprima) | Workload `wasm-tools` |
| Android 9 o successivo | `src/PaddleGrandMaster.Android` | Android 3.8.6.1 | Workload `android`, Android SDK e un JDK |

I comandi sono in [Generare le versioni browser e Android](docs/03-how-to/README.it.md#generare-le-versioni-browser-e-android).

## Come eseguirlo

```bash
dotnet run --project src/PaddleGrandMaster
dotnet test
```

Alla prima compilazione, il progetto ripristina gli strumenti di contenuto di MonoGame
(`.config/dotnet-tools.json`) e genera i font.

## Come giocare

| | Tastiera | Mouse | Gamepad | Tocco |
|---|---|---|---|---|
| Muovere la racchetta | W/S o frecce | Muovere su e giù | Levetta sinistra o croce direzionale | Dito sulla metà sinistra |
| Menu | Frecce, Invio, Esc | Passaggio del cursore, clic, rotellina | Croce direzionale, A, B | Pulsanti sullo schermo, o due tocchi sulla riga |
| Boost (con la barra piena) | Spazio | Clic sinistro | A o X | Tocca la metà destra |
| Pausa | Esc o P | — | Start | Pulsante in alto |
| Schermo intero | F11 o Alt+Invio | — | — | — |
| Screenshot | F2 | — | — | — |
| Registrare un video (serve ffmpeg) | F3 | — | — | — |

Il controllo si sceglie in **Opzioni**. L'angolo di uscita dipende dal punto della racchetta
in cui la palla colpisce: colpisci con il bordo per tiri angolati. Ogni colpo carica la barra
del **boost** (i colpi con il bordo caricano di più); quando è piena, attivala e il tuo
prossimo colpo sarà molto più veloce.

Nelle build Debug, **F9** vince e **F10** perde la partita in corso, utile per esplorare le
fasi successive ([dettagli](docs/04-tournament/README.it.md#modalità-debug)). Per
ricominciare la carriera, usa **Azzera carriera** nella schermata del campionato.

## Impara dal codice

| Capitolo | Cosa imparerai |
|---|---|
| [1. Architettura](docs/01-architecture/README.it.md) | Livelli, la regola "il Core non conosce MonoGame", pattern, confronto con le applicazioni aziendali |
| [2. La vita di un frame](docs/02-game-loop/README.it.md) | Il game loop, passo temporale fisso, input, scene, collisione continua |
| [3. Ricette](docs/03-how-to/README.it.md) | Creare una schermata, un testo, una lingua, un'opzione, una regola, un suono; regolare la difficoltà |
| [4. Design del campionato](docs/04-tournament/README.it.md) | Fasi, rivali, tabellone, trofeo, modalità debug e salvataggio basato sul seme |
| [5. Audio](docs/05-audio/README.it.md) | Come suoni e musica vengono sintetizzati senza file |

Regole garantite dalla compilazione: gli avvisi sono errori, niente implicit usings, tipi
di riferimento nullable e **documentazione XML obbligatoria** per ogni membro pubblico.

## Contributi e licenza

I contributi sono benvenuti: vedi il [CONTRIBUTING](CONTRIBUTING.it.md). Il codice è sotto
la [licenza MIT](LICENSE).

## Crediti

Concept originale: [Paddle Grand Master: The World Circuit](https://github.com/cpzjunior/project-ideas/tree/main/game-concepts/beginner/paddle-grand-master-the-world-circuit), dal repository [project-ideas](https://github.com/cpzjunior/project-ideas).

Font: [Archivo Black](https://github.com/Omnibus-Type/ArchivoBlack) e Anonymous Pro
(Mark Simonson), entrambi sotto la SIL Open Font License (vedi `src/PaddleGrandMaster/Content/Fonts`).
Musica ed effetti sonori: originali, generati dal codice del gioco.
