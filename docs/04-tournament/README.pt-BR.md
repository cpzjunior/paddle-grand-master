| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 4. Design do campeonato

## Fluxo

```mermaid
flowchart LR
    Menu[Menu principal] -->|Campeonato| P{Tem perfil?}
    P -->|não| Perfil[Perfil: nome + país]
    P -->|sim| Etapas[Lista de etapas]
    Perfil --> Etapas
    Etapas --> Chave[Chaveamento]
    Chave -->|Jogar| Partida
    Partida --> Resultado
    Resultado -->|Continuar| Chave
    Resultado -->|venceu a final| Trofeu[Cerimônia do troféu]
    Trofeu -->|Próximo torneio| Proxima[Chave da próxima etapa]
    Trofeu -->|última etapa| Menu
    Chave -->|Eliminado| Denovo[Tentar de novo com novo sorteio]
```

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-095159.png" alt="Tela do campeonato"><br><sub>Tela do campeonato</sub></td>
</tr>
</table>

## Etapas

Cada etapa é um novo nível: os rivais melhoram **e** a física muda.

| Etapa | Rivais | Regras |
|---|---|---|
| Regional (iniciante) | Amadores do seu país; nunca preveem o quique na parede | 1 set, bola lenta que quase não acelera, raquetes longas |
| Nacional | Os melhores do seu país | Melhor de 3, bola e raquetes normais |
| Mundial | 7 campeões de 7 outros países | Melhor de 3, bola rápida, raquetes curtas e mais perto do centro |
| Universal | Alienígenas, numa arena estrelada | Bola rápida como no Mundial, mais física alterada: gravidade nas quartas, raquetes que encolhem na semifinal, bola dupla ou o caos cósmico do **Omega Paddlemind** (bola dupla + gravidade) na final |

Vencer uma etapa libera a próxima. As regras de cada etapa são fixas de propósito: a
customização fica na partida rápida.

A dificuldade foi calibrada por simulação: "jogadores de referência" da CPU, de cada nível,
disputaram centenas de partidas contra cada etapa. Um jogador de nível iniciante vence cerca
de dois terços das partidas do Regional; o Torneio Universal desafia até o perfil Mestre.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-095308.png" alt="Regra da arena: Gravidade forte"><br><sub>Regra da arena: Gravidade forte</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-095336.png" alt="Final com caos cósmico"><br><sub>Final com caos cósmico</sub></td>
</tr>
</table>

## Rivais

O `StageCatalog.CreateRivals` cria 7 rivais por chave:

- **Nomes** combinam nomes e sobrenomes de uma lista por cultura (`NamePools`), então os
  rivais são pessoas fictícias. O `CountryCatalog` liga cada país a uma cultura.
- **Estilo** vem de um `CpuProfile` tirado da faixa de habilidade da etapa: tempo de reação,
  velocidade, erro de mira, se prevê o quique na parede e o quanto mira na ponta da raquete
  (ângulos fechados). Cada rival é uma mistura diferente.
- **Rating** (1 a 100) resume o perfil. Ele decide as partidas entre CPUs sem simulá-las: o
  rival mais forte tem mais chance de vencer, mas não certeza.

## Chaveamento

Eliminação simples com 8 competidores. O jogador é o cabeça de chave 1: enfrenta o rival
mais fraco primeiro e o mais forte só na final, uma curva de dificuldade natural. Quem perde
é eliminado e pode tentar a etapa de novo, com um novo sorteio.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-095202.png" alt="Chaveamento do Circuito Regional"><br><sub>Chaveamento do Circuito Regional</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-095328.png" alt="Chaveamento do Torneio Universal"><br><sub>Chaveamento do Torneio Universal</sub></td>
</tr>
</table>

## Cerimônia do troféu

Vencer uma final abre uma tela com troféu e confete (o confete some quando os efeitos de
movimento estão desligados). Ela oferece **Próximo torneio**; depois da última etapa, só o
menu principal.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-095220.png" alt="Campeão do Circuito Regional"><br><sub>Campeão do Circuito Regional</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-095237.png" alt="Campeão do Campeonato Nacional"><br><sub>Campeão do Campeonato Nacional</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-095256.png" alt="Campeão do Circuito Mundial"><br><sub>Campeão do Circuito Mundial</sub></td>
</tr>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-095341.png" alt="Campeão do Torneio Universal"><br><sub>Campeão do Torneio Universal</sub></td>
</tr>
</table>

## Modo debug

Nas compilações Debug (o padrão do `dotnet run`), aperte **F9** durante uma partida para
vencê-la na hora, ou **F10** para perdê-la. Um aviso pequeno no topo da quadra lembra disso.
O `Match.ForceWin` distribui os pontos restantes pelo fluxo normal, então eventos, placar
dos sets, chaveamento e cerimônia do troféu funcionam igual a uma partida de verdade. As
compilações Release (`dotnet run -c Release`) não têm essas teclas.

## Salvamento: semente + vitórias

A chave nunca é salva nome por nome. O `CareerProgress.CurrentRun` guarda só **a semente e
quantas partidas o jogador venceu**. Como toda a aleatoriedade vem da semente, o
`Bracket.Restore` reconstrói exatamente a mesma chave. Essa técnica, comum em jogos (fases
procedurais, replays), deixa o arquivo pequeno:

```json
{
  "Profile": { "Name": "Ana", "CountryCode": "BR" },
  "Titles": [ "Regional" ],
  "CurrentRun": { "Stage": "National", "Seed": 1840211, "RoundsWon": 1 }
}
```

Os arquivos ficam em `%APPDATA%\PaddleGrandMaster` (Windows) ou `~/.config/PaddleGrandMaster`
(Linux/macOS). Para recomeçar, use **Reiniciar carreira** na lista de etapas (o perfil é
mantido) ou apague o `career.json`.

Anterior: [3. Receitas](../03-how-to/README.pt-BR.md) · Próximo: [5. Áudio](../05-audio/README.pt-BR.md)
