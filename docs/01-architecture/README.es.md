| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 1. Arquitectura

Este capítulo explica **cómo está organizado el código y por qué**. Si has trabajado con
aplicaciones empresariales (DDD, Clean Architecture), muchas ideas te resultarán
familiares. Algunas son distintas a propósito, porque los juegos tienen otras necesidades.

## La regla principal: el Core no conoce MonoGame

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
    subgraph Core [Core: C# puro, sin MonoGame]
        Match
        Scoreboard
        CpuController
        Tournament
        EventBus
    end
```

Todo lo que está en `Core/` es C# puro. Usa `System.Numerics.Vector2`, nunca los tipos de
MonoGame. Las flechas solo apuntan **hacia** el Core, nunca hacia fuera.

Por qué importa:

- **Comprobable.** Una partida entera se juega dentro de una prueba, en milisegundos, sin
  abrir ventana (`MatchTests.Full_match_against_the_cpu_finishes_with_consistent_events`).
- **Reutilizable.** La partida rápida y la del campeonato usan la misma clase `Match`; solo
  cambian las `MatchRules`.
- **Portable.** Si el próximo juego de la serie usa otro framework, el Core lo acompaña.

## Carpeta por carpeta

| Carpeta | Qué contiene | Equivalente empresarial |
|---|---|---|
| `Core/` | Reglas de la partida, física de la bola, marcador, CPU, reglas de arena, bus de eventos | Dominio |
| `Core/Tournament/` | Etapas, países, nombres de rivales, cuadro, progreso de la carrera | Dominio (otro agregado) |
| `Scenes/` | Una clase por pantalla, más la máquina de estados de escenas | Aplicación / controllers |
| `Scenes/Tournament/` | Pantallas de perfil, lista de etapas, cuadro y trofeo | Aplicación |
| `UI/` | El componente `Menu`, usado por todas las pantallas | Componentes de interfaz |
| `Rendering/` | Dibujo de formas y textos, temas de colores | Infraestructura (salida) |
| `Input/` | Teclado, ratón, mando, pantalla táctil y texto escrito | Infraestructura (entrada) |
| `Platform/` | Lo que cambia entre escritorio, navegador y Android | Adaptadores (puertos) |
| `Audio/`, `Audio/Music/` | Efectos y música sintetizados por código | Infraestructura |
| `Localization/` | Traducciones leídas de `Content/Lang/*.json` | Infraestructura |
| `Settings/` | Preferencias y carrera guardadas en JSON | Infraestructura (persistencia) |
| `PaddleGame.cs` | Crea y conecta todo | Composition root (el `Program.cs` de una API) |

El juego tiene un único proyecto: las capas se separan por carpeta y namespace, no por
assembly. Para un juego de este tamaño es suficiente y mantiene la compilación simple.

## Un juego, varias plataformas

`Platform/IGamePlatform.cs` enumera todo lo que cambia entre sistemas: dónde se guardan las
partidas, si el juego puede cerrarse, qué controles existen, cómo se escribe un nombre. Las
escenas hacen preguntas ("¿puedo salir?") y nunca comprueban en qué sistema están.

| Proyecto | Clase de plataforma | Partidas | Queda fuera |
|---|---|---|---|
| `src/PaddleGrandMaster` | `DesktopPlatform` | Archivos | — |
| `src/PaddleGrandMaster.Web` | `WebPlatform` | `localStorage` del navegador | Capturas, "Salir" |
| `src/PaddleGrandMaster.Android` | `AndroidPlatform` | Archivos de la aplicación | Capturas, opciones de ventana |

Los proyectos web y Android incluyen los archivos del proyecto de escritorio, en lugar de
referenciar una biblioteca, porque cada uno compila con un paquete distinto de MonoGame.

Los controles táctiles siguen la misma idea: `TouchPaddle` no conoce dispositivos, así que las pruebas juegan
con dedos inventados, y `TouchLayout` dice dónde está cada cosa, para el dibujo y para la entrada. La pista
se divide en dos mitades, en lugar de tener botones pequeños, porque los ojos siguen la bola.

## Qué cambia respecto a una aplicación empresarial

| Aplicación empresarial | Este juego | Por qué |
|---|---|---|
| Las peticiones van y vienen | Un **bucle** se ejecuta 60 veces por segundo | El mundo cambia aunque nadie haga clic |
| I/O asíncrono en todas partes | Todo es **síncrono** dentro de un frame | El frame debe terminar en unos 16 ms, de forma predecible |
| Repositorios, ORMs | Un archivo JSON por objeto (`JsonFileStore<T>`) | Pocos datos, todos locales |
| Los servicios se llaman entre sí | La partida **publica eventos**; los demás reaccionan | Añadir una reacción nunca toca la partida |
| Contenedor de inyección de dependencias | Un **composition root** escrito a mano | Pocos servicios; la conexión explícita es más fácil de seguir |

### ¿Y el ECS?

Un *Entity Component System* brilla cuando hay miles de objetos parecidos (proyectiles,
partículas, unidades). Aquí hay dos paletas y una o dos bolas, así que unas pocas clases
bien nombradas son más claras. El bus de eventos ya aporta casi todo el desacoplamiento, sin
la estructura extra. Un próximo juego de la serie, con muchos objetos, es mejor lugar para
el ECS.

## Patrones, y dónde encontrarlos

| Patrón | Dónde | En una frase |
|---|---|---|
| Máquina de estados | `Scenes/SceneManager.cs`, `Core/Match.cs` (`MatchPhase`) | Un estado a la vez; las transiciones son explícitas |
| Observer / bus de eventos | `Core/Events/` | Quien publica no conoce a quien escucha |
| Strategy | `IPaddleController`: teclado, ratón, mando, CPU | Misma interfaz, comportamientos intercambiables |
| Composition root | `PaddleGame.LoadContent` | Todos los servicios se crean en un solo lugar |
| Objetos de valor / records | `MatchRules`, `PaddleCommand`, `SetResult` | Datos inmutables, modificados con `with` |
| Aleatoriedad con semilla | `Bracket`, pruebas | Misma semilla, mismo resultado: guardados y pruebas reproducibles |

## Reglas de calidad garantizadas por la compilación

Están en `Directory.Build.props` y `PaddleGrandMaster.csproj`:

- **Las advertencias son errores** (`TreatWarningsAsErrors`).
- **Sin implicit usings**: cada archivo declara lo que usa.
- **Tipos de referencia anulables**: el compilador señala posibles `null`.
- **Documentación XML obligatoria**: un tipo o miembro público sin `/// <summary>` rompe la
  compilación (advertencia `CS1591`). Los miembros privados también se documentan, por
  convención.

Siguiente: [2. La vida de un frame](../02-game-loop/README.es.md)
