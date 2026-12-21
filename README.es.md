| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# Paddle Grand Master

Juego arcade para un jugador inspirado en Pong, hecho con MonoGame (C#/.NET). Sube del
Circuito Regional al Torneo Universal enfrentando a rivales controlados por la CPU, cada uno
con su estilo, o arma una partida rápida a tu gusto.

Este es también un **juego didáctico**, hecho con la skill
[create-didactic-monogame](https://github.com/cpzjunior/skills/tree/main/game-development/create-didactic-monogame): el código está
documentado por completo, y la [documentación](#aprende-del-código) explica cómo y por qué
está construido así.

## Qué ofrece el juego

- **Campeonato:** Regional (principiante) → Nacional → Mundial → Universal. Cuadros de 8,
  rivales ficticios con nombre, país y estilo de juego. Cada etapa cambia la física, no
  solo los rivales; el Torneo Universal trae gravedad, paletas que encogen y bola doble. Una
  ceremonia con trofeo celebra cada título.
- **Partida rápida:** puntos por set, número de sets, ventaja de 2 puntos, tamaño y
  distancia de las paletas al centro, velocidad y aceleración de la bola, dificultad de la
  CPU y reglas especiales (gravedad fuerte, bola doble, paletas que encogen, caos cósmico).
- **Opciones:** 5 idiomas (English, Português, Español, Italiano, Deutsch); volumen general,
  de la música y de los efectos; teclado, ratón o mando; pantalla completa; 4 temas de
  colores; color de la paleta; y un interruptor para los efectos de movimiento.
- **Ningún archivo de sonido:** los efectos y la música del menú se sintetizan por código.

## Capturas de pantalla

> Las capturas muestran el juego en portugués; cambia el idioma en **Opciones**.

<table>
<tr>
<td align="center"><img src="docs/media/images/screenshot-20261221-095046.png" alt="Menú principal"><br><sub>Menú principal</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261221-095053.png" alt="Partido"><br><sub>Partido</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261221-095119.png" alt="Bola con boost"><br><sub>Bola con boost</sub></td>
</tr>
<tr>
<td align="center"><img src="docs/media/images/screenshot-20261221-095148.png" alt="Resultado del partido"><br><sub>Resultado del partido</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261221-095159.png" alt="Pantalla del campeonato"><br><sub>Pantalla del campeonato</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261221-095202.png" alt="Cuadro del Circuito Regional"><br><sub>Cuadro del Circuito Regional</sub></td>
</tr>
<tr>
<td align="center"><img src="docs/media/images/screenshot-20261221-095308.png" alt="Regla de la arena: Gravedad fuerte"><br><sub>Regla de la arena: Gravedad fuerte</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261221-095336.png" alt="Final con caos cósmico"><br><sub>Final con caos cósmico</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261221-095341.png" alt="Campeón del Torneo Universal"><br><sub>Campeón del Torneo Universal</sub></td>
</tr>
</table>

## Vídeos

> **Nota:** los vídeos no tienen sonido. MonoGame no expone la mezcla de audio, así que el grabador del juego (F3) captura solo la imagen.

Haz clic en una imagen para abrir el vídeo.

<table>
<tr>
<td align="center"><a href="docs/media/videos/video-20261221-095349.mp4"><img src="docs/media/images/screenshot-20261221-095053.png" alt="Partido"></a><br><sub>▶ Partido</sub></td>
<td align="center"><a href="docs/media/videos/video-20261221-095508.mp4"><img src="docs/media/images/screenshot-20261221-095119.png" alt="Bola doble"></a><br><sub>▶ Bola doble</sub></td>
<td align="center"><a href="docs/media/videos/video-20261221-095637.mp4"><img src="docs/media/images/screenshot-20261221-095336.png" alt="Paletas que encogen"></a><br><sub>▶ Paletas que encogen</sub></td>
</tr>
</table>

## Requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Windows, Linux o macOS (MonoGame DesktopGL)

## Cómo ejecutarlo

```bash
dotnet run --project src/PaddleGrandMaster
dotnet test
```

En la primera compilación, el proyecto restaura las herramientas de contenido de MonoGame
(`.config/dotnet-tools.json`) y genera las fuentes.

## Cómo jugar

| | Teclado | Ratón | Mando |
|---|---|---|---|
| Mover la paleta | W/S o flechas | Mover arriba y abajo | Stick izquierdo o cruceta |
| Menús | Flechas, Enter, Esc | Pasar el cursor, clic, rueda | Cruceta, A, B |
| Boost (con la barra llena) | Espacio | Clic izquierdo | A o X |
| Pausa | Esc o P | — | Start |
| Pantalla completa | F11 o Alt+Enter | — | — |
| Captura de pantalla | F2 | — | — |
| Grabar vídeo (requiere ffmpeg) | F3 | — | — |

El control se elige en **Opciones**. El ángulo de salida depende del punto de la paleta
donde golpea la bola: golpea con el borde para enviar tiros angulados. Cada golpe carga la
barra de **boost** (los golpes con el borde cargan más); llena, actívala y tu siguiente golpe
sale mucho más rápido.

En las compilaciones Debug, **F9** gana y **F10** pierde la partida actual, algo útil para
explorar las etapas siguientes ([detalles](docs/04-tournament/README.es.md#modo-debug)).
Para empezar la carrera de nuevo, usa **Reiniciar carrera** en la pantalla del campeonato.

## Aprende del código

| Capítulo | Qué vas a aprender |
|---|---|
| [1. Arquitectura](docs/01-architecture/README.es.md) | Capas, la regla "el Core no conoce MonoGame", patrones, comparación con aplicaciones empresariales |
| [2. La vida de un frame](docs/02-game-loop/README.es.md) | El game loop, paso de tiempo fijo, entrada, escenas, colisión continua |
| [3. Recetas](docs/03-how-to/README.es.md) | Crear una pantalla, un texto, un idioma, una opción, una regla, un sonido; ajustar la dificultad |
| [4. Diseño del campeonato](docs/04-tournament/README.es.md) | Etapas, rivales, cuadro, trofeo, modo debug y el guardado por semilla |
| [5. Audio](docs/05-audio/README.es.md) | Cómo se sintetizan sonidos y música sin archivos |

Reglas garantizadas por la compilación: las advertencias son errores, sin implicit usings,
tipos de referencia anulables y **documentación XML obligatoria** en todo miembro público.

## Contribución y licencia

Las contribuciones son bienvenidas: consulta el [CONTRIBUTING](CONTRIBUTING.es.md). El
código está bajo la [licencia MIT](LICENSE).

## Créditos

Concepto original: [Paddle Grand Master: The World Circuit](https://github.com/cpzjunior/project-ideas/tree/main/game-concepts/beginner/paddle-grand-master-the-world-circuit), del repositorio [project-ideas](https://github.com/cpzjunior/project-ideas).

Fuentes: [Archivo Black](https://github.com/Omnibus-Type/ArchivoBlack) y Anonymous Pro
(Mark Simonson), ambas bajo la SIL Open Font License (ver `src/PaddleGrandMaster/Content/Fonts`).
Música y efectos de sonido: originales, generados por el código del juego.
