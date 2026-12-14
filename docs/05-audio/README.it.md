| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 5. Audio: suoni e musica senza file audio

Il gioco non contiene alcun `.wav` o `.mp3`. Ogni suono viene **sintetizzato dal codice**
all'avvio e consegnato a MonoGame come `SoundEffect`.

## Come nasce un suono

Un suono è una lista di numeri (*campioni*), decine di migliaia al secondo, che descrivono
come si muove l'altoparlante. `ToneGenerator` scrive questi numeri:

1. **Oscillatore:** un'onda che si ripete. L'onda *quadra* suona ruvida (il classico
   arcade); quella *triangolare* suona morbida, più simile a un flauto.
2. **Inviluppo:** il volume del suono nel tempo. Una salita rapida evita i clic; la
   dissolvenza dà il "blip".
3. **PCM a 16 bit:** ogni campione diventa un numero tra -32768 e 32767, il formato che
   MonoGame riproduce.

Il colpo della racchetta diventa più acuto man mano che la palla accelera: l'audio avvisa il
giocatore che lo scambio si sta scaldando.

## La musica

`Audio/Music/` contiene un piccolo sintetizzatore:

- `Song` e `Note` descrivono la musica come dati (altezza, inizio, durata, strumento).
- `MenuTheme` è lo spartito: 16 battute a 110 BPM, accordi Do - La minore - Fa - Sol e una
  sezione centrale contrastante.
- `SongRenderer` trasforma lo spartito in campioni: melodia, accordi arpeggiati, basso e una
  grancassa morbida e, alla fine, un leggero filtro passa-basso.

### Regole che la rendono piacevole per ore

| Regola | Perché | Verificato da |
|---|---|---|
| Melodia solo su Do Re Mi Sol La (scala pentatonica) | Nessuna nota dissonante | `MusicTests` |
| Niente sopra il Sol5 (784 Hz) | Gli acuti stancano l'orecchio | `MusicTests` |
| Onde triangolari e filtro passa-basso | Timbro morbido, senza asprezze | — |
| Pause e una sezione senza batteria | L'orecchio riposa | — |
| Picco a 0,55; musica al 60% del volume degli effetti | Mai più forte del gioco | `MusicTests` (picco) |

`MusicService` la riproduce in loop con dissolvenze: suona nei menu, si spegne durante le
partite e riprende da dove si era fermata.

Precedente: [4. Design del campionato](../04-tournament/README.it.md) · Torna al [README](../../README.it.md)
