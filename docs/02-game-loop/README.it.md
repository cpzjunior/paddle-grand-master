| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 2. La vita di un frame

Un gioco è un ciclo: **leggere l'input → aggiornare il mondo → disegnarlo**, circa 60 volte
al secondo. MonoGame esegue il ciclo; il gioco riempie ogni passaggio.

## Avvio

1. `Program.cs` crea `PaddleGame` e chiama `Run()`.
2. Il costruttore di `PaddleGame` configura la finestra e il ciclo:
   `IsFixedTimeStep = true` con `TargetElapsedTime = 1/60 s`.
3. MonoGame chiama `LoadContent()`, il **composition root**: carica impostazioni e
   carriera, legge le traduzioni, sintetizza suoni e musica, carica i font e costruisce
   `GameServices`. La prima scena è quella della lingua al primo avvio e, in seguito, il
   menu principale.

## A ogni frame

```mermaid
sequenceDiagram
    participant M as MonoGame
    participant G as PaddleGame
    participant I as InputState
    participant S as SceneManager
    participant Sc as Scena corrente
    participant Mu as MusicService
    participant R as Renderer
    M->>G: Update(gameTime)
    G->>I: Update() (tastiera, mouse, gamepad, testo)
    G->>S: Update(dt)
    S->>S: applica il cambio di scena in sospeso
    S->>Sc: Update(dt)
    G->>Mu: Update(dt, la scena usa la musica del menu?)
    M->>G: Draw(gameTime)
    G->>R: BeginFrame()
    G->>S: Draw(renderer)
    S->>Sc: Draw(renderer)
    G->>R: EndFrame() (scala alla finestra)
```

### Perché un passo temporale fisso?

Con un `dt` fisso di 1/60 s, la palla percorre esattamente la stessa distanza a ogni passo,
su qualsiasi computer. La fisica diventa **deterministica**: i test possono ripetere una
partita e ottenere sempre lo stesso risultato.

### Perché "appena premuto" richiede due istantanee

`InputState` conserva lo stato di questo frame **e** di quello precedente. Un tasto è
*premuto* solo quando è giù adesso ed era su prima. Senza questo, tenere premuto Invio
attiverebbe una voce di menu 60 volte al secondo.

### Perché il cambio di scena è rimandato

`SceneManager.Switch(successiva)` memorizza soltanto la scena successiva; il cambio avviene
all'inizio dell'update seguente. Così una scena può chiedere il cambio a metà del proprio
`Update` senza essere smontata mentre il suo codice è ancora in esecuzione.

## Dentro una partita

`MatchScene.Update` fa, in quest'ordine:

1. Controlla la pausa (Esc, P o Start) e, nelle build Debug, i tasti F9/F10 che forzano il
   risultato.
2. Chiede un `PaddleCommand` a ogni controllo: quello del giocatore (tastiera, mouse o
   gamepad) e quello della CPU. Entrambi implementano `IPaddleController`.
3. Chiama `Match.Update(dt, sinistra, destra)`. La partita muove racchette e palle, applica
   la gravità quando l'arena ce l'ha, risolve collisioni, punti e barre del boost, e **pubblica eventi**
   (`BallHitPaddle`, `PointScored`...).
4. Gli handler della scena riproducono i suoni e avviano gli effetti visivi (lampo,
   tremolio, scia).
5. Quando la partita finisce, chiede a `MatchSetup.OnFinished` quale sia la scena successiva.

### Collisione continua (*swept*) in un'immagine

Una palla veloce può percorrere 20 unità in un passo, più dello spessore della racchetta.
Chiedere "la palla è dentro la racchetta adesso?" le permetterebbe di attraversarla
(*tunneling*). `Match.TryBounce` chiede invece **se il percorso ha attraversato la faccia
della racchetta durante il passo**, e dove.

```
 precedente ●───────────┼────────● successiva
                        │ ← faccia della racchetta: attraversamento rilevato, rimbalza qui
```

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-095053.png" alt="Partita"><br><sub>Partita</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-095119.png" alt="Palla con boost"><br><sub>Palla con boost</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-095148.png" alt="Risultato della partita"><br><sub>Risultato della partita</sub></td>
</tr>
</table>

## Disegno

Le scene disegnano su uno **schermo virtuale fisso di 1280x720**. `Renderer.EndFrame` lo
scala alla finestra reale, aggiungendo bande nere quando le proporzioni sono diverse. La
posizione del mouse passa per `Renderer.ScreenToVirtual`, quindi le scene ragionano solo in
coordinate virtuali.

Precedente: [1. Architettura](../01-architecture/README.it.md) · Successivo: [3. Ricette](../03-how-to/README.it.md)
