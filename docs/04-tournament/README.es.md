| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 4. Diseño del campeonato

## Flujo

```mermaid
flowchart LR
    Menu[Menú principal] -->|Campeonato| P{¿Tiene perfil?}
    P -->|no| Perfil[Perfil: nombre + país]
    P -->|sí| Etapas[Lista de etapas]
    Perfil --> Etapas
    Etapas --> Cuadro
    Cuadro -->|Jugar| Partida
    Partida --> Resultado
    Resultado -->|Continuar| Cuadro
    Resultado -->|ganó la final| Trofeo[Ceremonia del trofeo]
    Trofeo -->|Siguiente torneo| Siguiente[Cuadro de la siguiente etapa]
    Trofeo -->|última etapa| Menu
    Cuadro -->|Eliminado| Otra[Intentar de nuevo con nuevo sorteo]
```

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-095159.png" alt="Pantalla del campeonato"><br><sub>Pantalla del campeonato</sub></td>
</tr>
</table>

## Etapas

Cada etapa es un nuevo nivel: los rivales mejoran **y** la física cambia.

| Etapa | Rivales | Reglas |
|---|---|---|
| Regional (principiante) | Aficionados de tu país; nunca prevén el rebote en la pared | 1 set, bola lenta que casi no acelera, paletas largas |
| Nacional | Los mejores de tu país | Al mejor de 3, bola y paletas normales |
| Mundial | 7 campeones de 7 países distintos | Al mejor de 3, bola rápida, paletas cortas y más cerca del centro |
| Universal | Alienígenas, en una arena estrellada | Bola rápida como en el Mundial, más física alterada: gravedad en cuartos, paletas que encogen en semifinal, bola doble o el caos cósmico de **Omega Paddlemind** (bola doble + gravedad) en la final |

Ganar una etapa desbloquea la siguiente. Las reglas de cada etapa son fijas a propósito: la
personalización está en la partida rápida.

La dificultad se calibró por simulación: "jugadores de referencia" de la CPU, de cada
nivel, jugaron cientos de partidas contra cada etapa. Un jugador de nivel principiante gana
cerca de dos tercios de las partidas del Regional; el Torneo Universal desafía incluso al
perfil Maestro.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-095308.png" alt="Regla de la arena: Gravedad fuerte"><br><sub>Regla de la arena: Gravedad fuerte</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-095336.png" alt="Final con caos cósmico"><br><sub>Final con caos cósmico</sub></td>
</tr>
</table>

## Rivales

`StageCatalog.CreateRivals` crea 7 rivales por cuadro:

- **Nombres** que combinan nombres y apellidos de una lista por cultura (`NamePools`), así
  que los rivales son personas ficticias. `CountryCatalog` asocia cada país a una cultura.
- **Estilo** a partir de un `CpuProfile` tomado de la franja de habilidad de la etapa:
  tiempo de reacción, velocidad, error de puntería, si prevé el rebote en la pared y cuánto
  apunta al borde de la paleta (ángulos cerrados). Cada rival es una mezcla distinta.
- **Rating** (1 a 100), que resume el perfil. Decide las partidas entre CPUs sin simularlas:
  el rival más fuerte tiene más probabilidad de ganar, pero no la certeza.

## Cuadro

Eliminación directa con 8 participantes. El jugador es el cabeza de serie 1: se enfrenta
primero al rival más débil y al más fuerte solo en la final, una curva de dificultad
natural. Quien pierde queda eliminado y puede repetir la etapa con un nuevo sorteo.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-095202.png" alt="Cuadro del Circuito Regional"><br><sub>Cuadro del Circuito Regional</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-095328.png" alt="Cuadro del Torneo Universal"><br><sub>Cuadro del Torneo Universal</sub></td>
</tr>
</table>

## Ceremonia del trofeo

Ganar una final abre una pantalla con trofeo y confeti (el confeti desaparece cuando los
efectos de movimiento están desactivados). Ofrece **Siguiente torneo**; tras la última
etapa, solo el menú principal.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-095220.png" alt="Campeón del Circuito Regional"><br><sub>Campeón del Circuito Regional</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-095237.png" alt="Campeón del Campeonato Nacional"><br><sub>Campeón del Campeonato Nacional</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-095256.png" alt="Campeón del Circuito Mundial"><br><sub>Campeón del Circuito Mundial</sub></td>
</tr>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-095341.png" alt="Campeón del Torneo Universal"><br><sub>Campeón del Torneo Universal</sub></td>
</tr>
</table>

## Modo debug

En las compilaciones Debug (las de `dotnet run` por defecto), pulsa **F9** durante una
partida para ganarla al instante, o **F10** para perderla. Un aviso pequeño en la parte
superior de la cancha lo recuerda. `Match.ForceWin` reparte los puntos restantes por el
flujo normal, así que eventos, marcador de sets, cuadro y ceremonia del trofeo funcionan
igual que en una partida real. Las compilaciones Release (`dotnet run -c Release`) no tienen
estas teclas.

## Guardado: semilla + victorias

El cuadro nunca se guarda nombre por nombre. `CareerProgress.CurrentRun` guarda solo **la
semilla y cuántas partidas ha ganado el jugador**. Como toda la aleatoriedad sale de la
semilla, `Bracket.Restore` reconstruye exactamente el mismo cuadro. Esta técnica, común en
juegos (niveles procedurales, repeticiones), mantiene el archivo pequeño:

```json
{
  "Profile": { "Name": "Ana", "CountryCode": "BR" },
  "Titles": [ "Regional" ],
  "CurrentRun": { "Stage": "National", "Seed": 1840211, "RoundsWon": 1 }
}
```

Los archivos están en `%APPDATA%\PaddleGrandMaster` (Windows) o
`~/.config/PaddleGrandMaster` (Linux/macOS). Para empezar de nuevo, usa **Reiniciar
carrera** en la lista de etapas (conserva el perfil) o borra `career.json`.

Anterior: [3. Recetas](../03-how-to/README.es.md) · Siguiente: [5. Audio](../05-audio/README.es.md)
