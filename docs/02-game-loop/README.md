| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 2. The life of a frame

A game is a loop: **read input → update the world → draw it**, about 60 times per second.
MonoGame runs the loop; the game fills in each step.

## Startup

1. `Program.cs` creates `PaddleGame` and calls `Run()`.
2. The `PaddleGame` constructor configures the window and the loop:
   `IsFixedTimeStep = true` with `TargetElapsedTime = 1/60 s`.
3. MonoGame calls `LoadContent()`, the **composition root**: settings and career are
   loaded, translations read, sounds and music synthesized, fonts loaded and
   `GameServices` built. The first scene is the language screen on the first launch and
   the main menu afterwards.

## Every frame

```mermaid
sequenceDiagram
    participant M as MonoGame
    participant G as PaddleGame
    participant I as InputState
    participant S as SceneManager
    participant Sc as Current scene
    participant Mu as MusicService
    participant R as Renderer
    M->>G: Update(gameTime)
    G->>I: Update() (keyboard, mouse, gamepad, typed text)
    G->>S: Update(dt)
    S->>S: apply pending scene switch
    S->>Sc: Update(dt)
    G->>Mu: Update(dt, does the scene play menu music?)
    M->>G: Draw(gameTime)
    G->>R: BeginFrame()
    G->>S: Draw(renderer)
    S->>Sc: Draw(renderer)
    G->>R: EndFrame() (scale to the window)
```

### Why a fixed time step?

With a fixed `dt` of 1/60 s, the ball moves exactly the same distance every step, on any
computer. Physics becomes **deterministic**: tests can replay a match and always get the
same result.

### Why "just pressed" needs two snapshots

`InputState` keeps the state of this frame **and** of the previous one. A key is
*pressed* only when it is down now and was up before. Without that, holding Enter would
activate a menu item 60 times per second.

### Why scene switches are deferred

`SceneManager.Switch(next)` only stores the next scene; the switch happens at the start of
the next update. A scene can therefore ask for a switch in the middle of its own `Update`
without being torn down while its code is still running.

## Inside a match

`MatchScene.Update` does, in order:

1. Checks the pause (Esc, P or Start) and, in Debug builds, the F9/F10 keys that force
   the result.
2. Asks each controller for a `PaddleCommand`: the player's (keyboard, mouse or gamepad)
   and the CPU's. Both implement `IPaddleController`.
3. Calls `Match.Update(dt, left, right)`. The match moves paddles and balls, applies
   gravity when the arena has it, resolves collisions, scoring and boost meters, and **publishes
   events** (`BallHitPaddle`, `PointScored`...).
4. The scene's event handlers play sounds and start visual effects (flash, shake, trail).
5. When the match ends, it asks `MatchSetup.OnFinished` which scene comes next.

### Swept collision in one picture

A fast ball can move 20 units in one step, more than the paddle's thickness. Asking "is the
ball inside the paddle now?" would let it pass through (*tunneling*). `Match.TryBounce`
asks instead **whether the path crossed the paddle face during this step**, and where.

```
 previous ●───────────┼────────● next
                      │ ← paddle face: crossing detected, bounce here
```

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-095053.png" alt="Match"><br><sub>Match</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-095119.png" alt="Boosted ball"><br><sub>Boosted ball</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-095148.png" alt="Match result"><br><sub>Match result</sub></td>
</tr>
</table>

## Drawing

Scenes draw on a fixed **1280x720 virtual screen**. `Renderer.EndFrame` scales it to the
real window, adding black bars when the proportions differ. Mouse positions go through
`Renderer.ScreenToVirtual`, so scenes only ever think in virtual coordinates.

Previous: [1. Architecture](../01-architecture/README.md) · Next: [3. How-to recipes](../03-how-to/README.md)
