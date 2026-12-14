| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 5. Audio: sonidos y música sin archivos de audio

El juego no incluye ningún `.wav` ni `.mp3`. Cada sonido se **sintetiza por código** al
abrir el juego y se entrega a MonoGame como un `SoundEffect`.

## Cómo se hace un sonido

Un sonido es una lista de números (*muestras*), decenas de miles por segundo, que describen
cómo se mueve el altavoz. `ToneGenerator` escribe esos números:

1. **Oscilador:** una onda que se repite. La onda *cuadrada* suena áspera (el arcade
   clásico); la *triangular* suena suave, más parecida a una flauta.
2. **Envolvente:** el volumen del sonido a lo largo del tiempo. Subir rápido evita
   chasquidos; el desvanecimiento da el "blip".
3. **PCM de 16 bits:** cada muestra se convierte en un número entre -32768 y 32767, el
   formato que reproduce MonoGame.

El golpe de la paleta se vuelve más agudo a medida que la bola acelera: el audio avisa al
jugador de que el peloteo se calienta.

## La música

`Audio/Music/` contiene un pequeño sintetizador:

- `Song` y `Note` describen la música como datos (altura, inicio, duración, instrumento).
- `MenuTheme` es la partitura: 16 compases a 110 BPM, acordes Do - La menor - Fa - Sol y una
  sección central contrastante.
- `SongRenderer` convierte la partitura en muestras: melodía, acordes arpegiados, bajo y un
  bombo suave y, al final, un filtro paso bajo ligero.

### Reglas que la mantienen agradable durante horas

| Regla | Por qué | Comprobado por |
|---|---|---|
| Melodía solo en Do Re Mi Sol La (escala pentatónica) | Ninguna nota disonante | `MusicTests` |
| Nada por encima de Sol5 (784 Hz) | Los agudos cansan el oído | `MusicTests` |
| Ondas triangulares y filtro paso bajo | Timbre suave, sin aspereza | — |
| Silencios y una sección sin batería | El oído descansa | — |
| Pico en 0,55; música al 60% del volumen de los efectos | Nunca más alta que el juego | `MusicTests` (pico) |

`MusicService` la reproduce en bucle con fundidos: suena en los menús, se apaga durante las
partidas y continúa donde se quedó.

Anterior: [4. Diseño del campeonato](../04-tournament/README.es.md) · Volver al [README](../../README.es.md)
