| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 4. Tournament design

## Flow

```mermaid
flowchart LR
    Menu[Main menu] -->|Tournament| P{Has a profile?}
    P -->|no| Profile[Profile: name + country]
    P -->|yes| Stages[Stage list]
    Profile --> Stages
    Stages --> Bracket
    Bracket -->|Play| Match
    Match --> Result
    Result -->|Continue| Bracket
    Result -->|won the final| Trophy[Trophy ceremony]
    Trophy -->|Next tournament| Next[Next stage bracket]
    Trophy -->|last stage| Menu
    Bracket -->|Eliminated| Retry[Try again with a new draw]
```

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-095159.png" alt="Championship screen"><br><sub>Championship screen</sub></td>
</tr>
</table>

## Stages

Each stage is a new level: the rivals get better **and** the physics change.

| Stage | Rivals | Rules |
|---|---|---|
| Regional (beginner) | Amateurs from your country; they never predict wall bounces | 1 set, slow ball that barely speeds up, long paddles |
| National | The best of your country | Best of 3, standard ball and paddles |
| World | 7 champions from 7 other countries | Best of 3, fast ball, short paddles closer to the center |
| Universal | Aliens, in a starry arena | Fast ball like the World stage, plus altered physics: gravity in the quarterfinal, shrinking paddles in the semifinal, double ball or the cosmic chaos of **Omega Paddlemind** (double ball + gravity) in the final |

Winning a stage unlocks the next one. Rules are fixed per stage on purpose: customization
belongs to quick matches.

The difficulty was tuned by simulation: CPU "reference players" of each level played
hundreds of matches against every stage. A beginner-level player wins about two thirds of
the Regional matches; the Universal Tournament challenges even the Master profile.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-095308.png" alt="Arena rule: Strong gravity"><br><sub>Arena rule: Strong gravity</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-095336.png" alt="Final with cosmic chaos"><br><sub>Final with cosmic chaos</sub></td>
</tr>
</table>

## Rivals

`StageCatalog.CreateRivals` builds 7 rivals per bracket:

- **Names** combine first and last names from a pool per culture (`NamePools`), so rivals
  are fictional people. `CountryCatalog` maps each country to a culture.
- **Style** comes from a `CpuProfile` taken from the stage's skill band: reaction time,
  speed, aim error, whether it predicts wall bounces and how much it aims for the paddle
  edge (sharp angles). Each rival is a different mix.
- **Rating** (1-100) summarizes the profile. It decides CPU-vs-CPU matches without
  simulating them: the stronger rival is more likely, but not certain, to win.

## Bracket

Single elimination with 8 entrants. The player is seed 1: they face the weakest rival first
and the strongest only in the final, a natural difficulty curve. Losing eliminates the
player; they can try the stage again with a new draw.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-095202.png" alt="Regional Circuit bracket"><br><sub>Regional Circuit bracket</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-095328.png" alt="Universal Tournament bracket"><br><sub>Universal Tournament bracket</sub></td>
</tr>
</table>

## Trophy ceremony

Winning a final opens a trophy screen with confetti (disabled when motion effects are off).
It offers **Next tournament**; after the last stage, only the main menu.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-095220.png" alt="Regional Circuit champion"><br><sub>Regional Circuit champion</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-095237.png" alt="National Championship champion"><br><sub>National Championship champion</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-095256.png" alt="World Circuit champion"><br><sub>World Circuit champion</sub></td>
</tr>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-095341.png" alt="Universal Tournament champion"><br><sub>Universal Tournament champion</sub></td>
</tr>
</table>

## Debug mode

In Debug builds (the default of `dotnet run`), press **F9** during a match to win it
instantly, or **F10** to lose it. A small hint at the top of the court reminds you.
`Match.ForceWin` awards the remaining points through the normal flow, so events, set
scores, the bracket and the trophy ceremony behave exactly as in a real match. Release
builds (`dotnet run -c Release`) don't include these keys.

## Saving: seed + wins

A bracket is never saved name by name. `CareerProgress.CurrentRun` stores only **the seed
and how many matches the player has won**. Because all randomness comes from the seed,
`Bracket.Restore` rebuilds exactly the same bracket. This common game technique
(procedural levels, replays) keeps the save file tiny:

```json
{
  "Profile": { "Name": "Ana", "CountryCode": "BR" },
  "Titles": [ "Regional" ],
  "CurrentRun": { "Stage": "National", "Seed": 1840211, "RoundsWon": 1 }
}
```

Files are in `%APPDATA%\PaddleGrandMaster` (Windows) or `~/.config/PaddleGrandMaster`
(Linux/macOS). To start over, use **Reset career** on the stage list (it keeps the
profile) or delete `career.json`.

Previous: [3. How-to recipes](../03-how-to/README.md) · Next: [5. Audio](../05-audio/README.md)
