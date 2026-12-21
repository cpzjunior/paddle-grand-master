| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 2. La vida de un frame

Un juego es un bucle: **leer la entrada → actualizar el mundo → dibujarlo**, unas 60 veces
por segundo. MonoGame ejecuta el bucle; el juego completa cada paso.

## Arranque

1. `Program.cs` crea `PaddleGame` y llama a `Run()`.
2. El constructor de `PaddleGame` configura la ventana y el bucle:
   `IsFixedTimeStep = true` con `TargetElapsedTime = 1/60 s`.
3. MonoGame llama a `LoadContent()`, el **composition root**: carga la configuración y la
   carrera, lee las traducciones, sintetiza sonidos y música, carga las fuentes y construye
   `GameServices`. La primera escena es la de idioma en el primer arranque y, después, el
   menú principal.

## En cada frame

```mermaid
sequenceDiagram
    participant M as MonoGame
    participant G as PaddleGame
    participant I as InputState
    participant S as SceneManager
    participant Sc as Escena actual
    participant Mu as MusicService
    participant R as Renderer
    M->>G: Update(gameTime)
    G->>I: Update() (teclado, ratón, mando, texto)
    G->>S: Update(dt)
    S->>S: aplica el cambio de escena pendiente
    S->>Sc: Update(dt)
    G->>Mu: Update(dt, ¿la escena usa la música del menú?)
    M->>G: Draw(gameTime)
    G->>R: BeginFrame()
    G->>S: Draw(renderer)
    S->>Sc: Draw(renderer)
    G->>R: EndFrame() (escala a la ventana)
```

### ¿Por qué un paso de tiempo fijo?

Con un `dt` fijo de 1/60 s, la bola recorre exactamente la misma distancia en cada paso, en
cualquier ordenador. La física se vuelve **determinista**: las pruebas pueden repetir una
partida y obtener siempre el mismo resultado.

### Por qué "recién pulsado" necesita dos instantáneas

`InputState` guarda el estado de este frame **y** del anterior. Una tecla está *pulsada*
solo cuando está abajo ahora y estaba arriba antes. Sin eso, mantener Enter activaría un
elemento del menú 60 veces por segundo.

### Por qué el cambio de escena se aplaza

`SceneManager.Switch(siguiente)` solo guarda la siguiente escena; el cambio ocurre al
comienzo del próximo update. Así, una escena puede pedir el cambio en medio de su propio
`Update` sin que la desmonten mientras su código sigue ejecutándose.

## Dentro de una partida

`MatchScene.Update` hace, en este orden:

1. Comprueba la pausa (Esc, P o Start) y, en las compilaciones Debug, las teclas F9/F10 que
   fuerzan el resultado.
2. Pide un `PaddleCommand` a cada control: el del jugador (teclado, ratón o mando) y el de la
   CPU. Ambos implementan `IPaddleController`.
3. Llama a `Match.Update(dt, izquierda, derecha)`. La partida mueve paletas y bolas, aplica
   la gravedad cuando la arena la tiene, resuelve colisiones, puntos y medidores de boost, y **publica eventos**
   (`BallHitPaddle`, `PointScored`...).
4. Los handlers de la escena reproducen los sonidos e inician los efectos visuales (brillo,
   temblor, estela).
5. Cuando la partida termina, pregunta a `MatchSetup.OnFinished` cuál es la siguiente escena.

### Colisión continua (*swept*) en una imagen

Una bola rápida puede recorrer 20 unidades en un paso, más que el grosor de la paleta.
Preguntar "¿la bola está dentro de la paleta ahora?" dejaría que la atraviese
(*tunneling*). `Match.TryBounce` pregunta en cambio **si el recorrido cruzó la cara de la
paleta durante el paso**, y dónde.

```
 anterior ●───────────┼────────● siguiente
                      │ ← cara de la paleta: cruce detectado, rebota aquí
```

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-095053.png" alt="Partido"><br><sub>Partido</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-095119.png" alt="Bola con boost"><br><sub>Bola con boost</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-095148.png" alt="Resultado del partido"><br><sub>Resultado del partido</sub></td>
</tr>
</table>

## Dibujo

Las escenas dibujan en una **pantalla virtual fija de 1280x720**. `Renderer.EndFrame` la
escala a la ventana real, con franjas negras cuando las proporciones difieren. La posición
del ratón pasa por `Renderer.ScreenToVirtual`, así que las escenas solo piensan en
coordenadas virtuales.

Anterior: [1. Arquitectura](../01-architecture/README.es.md) · Siguiente: [3. Recetas](../03-how-to/README.es.md)
