| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 4. Design del campionato

## Flusso

```mermaid
flowchart LR
    Menu[Menu principale] -->|Campionato| P{Ha un profilo?}
    P -->|no| Profilo[Profilo: nome + paese]
    P -->|sì| Fasi[Elenco delle fasi]
    Profilo --> Fasi
    Fasi --> Tabellone
    Tabellone -->|Gioca| Partita
    Partita --> Risultato
    Risultato -->|Continua| Tabellone
    Risultato -->|vinta la finale| Trofeo[Cerimonia del trofeo]
    Trofeo -->|Torneo successivo| Successiva[Tabellone della fase successiva]
    Trofeo -->|ultima fase| Menu
    Tabellone -->|Eliminato| Riprova[Riprova con un nuovo sorteggio]
```

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-095159.png" alt="Schermata del campionato"><br><sub>Schermata del campionato</sub></td>
</tr>
</table>

## Fasi

Ogni fase è un nuovo livello: i rivali migliorano **e** la fisica cambia.

| Fase | Rivali | Regole |
|---|---|---|
| Regionale (principiante) | Dilettanti del tuo paese; non prevedono mai il rimbalzo sulla parete | 1 set, palla lenta che accelera appena, racchette lunghe |
| Nazionale | I migliori del tuo paese | Al meglio dei 3, palla e racchette normali |
| Mondiale | 7 campioni di 7 altri paesi | Al meglio dei 3, palla veloce, racchette corte e più vicine al centro |
| Universale | Alieni, in un'arena stellata | Palla veloce come nel Mondiale, più fisica alterata: gravità nei quarti, racchette che si accorciano in semifinale, doppia palla o il caos cosmico di **Omega Paddlemind** (doppia palla + gravità) in finale |

Vincere una fase sblocca la successiva. Le regole di ogni fase sono fisse di proposito: la
personalizzazione appartiene alla partita veloce.

La difficoltà è stata calibrata con simulazioni: "giocatori di riferimento" della CPU, di
ogni livello, hanno disputato centinaia di partite contro ogni fase. Un giocatore di livello
principiante vince circa due terzi delle partite del Regionale; il Torneo Universale mette
alla prova perfino il profilo Maestro.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-095308.png" alt="Regola dell'arena: Gravità forte"><br><sub>Regola dell'arena: Gravità forte</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-095336.png" alt="Finale con caos cosmico"><br><sub>Finale con caos cosmico</sub></td>
</tr>
</table>

## Rivali

`StageCatalog.CreateRivals` crea 7 rivali per tabellone:

- **Nomi** che combinano nomi e cognomi da un elenco per cultura (`NamePools`), quindi i
  rivali sono persone immaginarie. `CountryCatalog` associa ogni paese a una cultura.
- **Stile** da un `CpuProfile` preso dalla fascia di abilità della fase: tempo di reazione,
  velocità, errore di mira, se prevede il rimbalzo sulla parete e quanto mira al bordo della
  racchetta (angoli stretti). Ogni rivale è una miscela diversa.
- **Rating** (da 1 a 100), che riassume il profilo. Decide le partite tra CPU senza
  simularle: il rivale più forte ha più probabilità di vincere, ma non la certezza.

## Tabellone

Eliminazione diretta con 8 partecipanti. Il giocatore è la testa di serie numero 1: affronta
prima il rivale più debole e il più forte solo in finale, una curva di difficoltà naturale.
Chi perde è eliminato e può ripetere la fase con un nuovo sorteggio.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-095202.png" alt="Tabellone del Circuito Regionale"><br><sub>Tabellone del Circuito Regionale</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-095328.png" alt="Tabellone del Torneo Universale"><br><sub>Tabellone del Torneo Universale</sub></td>
</tr>
</table>

## Cerimonia del trofeo

Vincere una finale apre una schermata con trofeo e coriandoli (i coriandoli spariscono
quando gli effetti di movimento sono disattivati). Offre **Torneo successivo**; dopo
l'ultima fase, solo il menu principale.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-095220.png" alt="Campione del Circuito Regionale"><br><sub>Campione del Circuito Regionale</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-095237.png" alt="Campione del Campionato Nazionale"><br><sub>Campione del Campionato Nazionale</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-095256.png" alt="Campione del Circuito Mondiale"><br><sub>Campione del Circuito Mondiale</sub></td>
</tr>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-095341.png" alt="Campione del Torneo Universale"><br><sub>Campione del Torneo Universale</sub></td>
</tr>
</table>

## Modalità debug

Nelle build Debug (quelle predefinite di `dotnet run`), premi **F9** durante una partita per
vincerla subito, o **F10** per perderla. Un piccolo avviso in cima al campo lo ricorda.
`Match.ForceWin` assegna i punti rimanenti attraverso il flusso normale, quindi eventi,
punteggio dei set, tabellone e cerimonia del trofeo funzionano come in una partita vera. Le
build Release (`dotnet run -c Release`) non hanno questi tasti.

## Salvataggio: seme + vittorie

Il tabellone non viene mai salvato nome per nome. `CareerProgress.CurrentRun` salva solo
**il seme e quante partite il giocatore ha vinto**. Poiché tutta la casualità deriva dal
seme, `Bracket.Restore` ricostruisce esattamente lo stesso tabellone. Questa tecnica, comune
nei giochi (livelli procedurali, replay), mantiene il file piccolo:

```json
{
  "Profile": { "Name": "Ana", "CountryCode": "BR" },
  "Titles": [ "Regional" ],
  "CurrentRun": { "Stage": "National", "Seed": 1840211, "RoundsWon": 1 }
}
```

I file si trovano in `%APPDATA%\PaddleGrandMaster` (Windows) o
`~/.config/PaddleGrandMaster` (Linux/macOS). Per ricominciare, usa **Azzera carriera**
nell'elenco delle fasi (il profilo resta) oppure elimina `career.json`.

Precedente: [3. Ricette](../03-how-to/README.it.md) · Successivo: [5. Audio](../05-audio/README.it.md)
