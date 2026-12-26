| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# Paddle Grand Master: The World Circuit

Jogo arcade single-player inspirado no Pong, feito com MonoGame (C#/.NET). Suba do Circuito
Regional ao Torneio Universal enfrentando rivais controlados pela CPU, cada um com seu
estilo, ou monte uma partida rápida do jeito que preferir.

Este também é um **jogo didático**, feito com a skill
[create-didactic-monogame](https://github.com/cpzjunior/skills/tree/main/game-development/create-didactic-monogame): o código é todo
documentado, e a [documentação](#aprenda-com-o-código) explica como e por que ele foi
construído assim.

## O que o jogo tem

- **Campeonato:** Regional (iniciante) → Nacional → Mundial → Universal. Chaves de 8,
  rivais fictícios com nome, país e estilo de jogo. Cada etapa muda a física, não só os
  rivais; o Torneio Universal traz gravidade, raquetes que encolhem e bola dupla. Uma
  cerimônia com troféu celebra cada título.
- **Partida rápida:** pontos por set, número de sets, vantagem de 2 pontos, tamanho e
  distância das raquetes até o centro, velocidade e aceleração da bola, dificuldade da CPU
  e regras especiais (gravidade forte, bola dupla, raquetes que encolhem, caos cósmico).
- **Opções:** 5 idiomas (English, Português, Español, Italiano, Deutsch); volume geral, da
  música e dos efeitos; teclado, mouse ou gamepad; tela cheia; 4 temas de cores; cor da
  raquete; e um botão para desligar os efeitos de movimento.
- **Nenhum arquivo de som:** efeitos e música do menu são sintetizados por código.

## Screenshots

> As capturas mostram o jogo em inglês; troque o idioma em **Opções**.

<table>
<tr>
<td align="center"><img src="docs/media/images/screenshot-20261222-075527.png" alt="Menu principal"><br><sub>Menu principal</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261222-075538.png" alt="Partida"><br><sub>Partida</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261222-075558.png" alt="Bola com boost"><br><sub>Bola com boost</sub></td>
</tr>
<tr>
<td align="center"><img src="docs/media/images/screenshot-20261222-075655.png" alt="Tela do campeonato"><br><sub>Tela do campeonato</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261222-075658.png" alt="Chaveamento do Circuito Regional"><br><sub>Chaveamento do Circuito Regional</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261222-075633.png" alt="Regra da arena: Gravidade forte"><br><sub>Regra da arena: Gravidade forte</sub></td>
</tr>
</table>

## Vídeos

> **Nota:** os vídeos não têm som. O MonoGame não expõe a mixagem de áudio, então o gravador do jogo (F3) captura só a imagem.

Clique numa imagem para abrir o vídeo.

<table>
<tr>
<td align="center"><a href="docs/media/videos/video-20261222-075735.mp4"><img src="docs/media/images/screenshot-20261222-075749.png" alt="Quartas do Circuito Regional"></a><br><sub>▶ Quartas do Circuito Regional</sub></td>
<td align="center"><a href="docs/media/videos/video-20261222-075951.mp4"><img src="docs/media/images/screenshot-20261222-075617.png" alt="Bola dupla"></a><br><sub>▶ Bola dupla</sub></td>
<td align="center"><a href="docs/media/videos/video-20261222-075824.mp4"><img src="docs/media/images/screenshot-20261222-075538.png" alt="Raquetes encolhem"></a><br><sub>▶ Raquetes encolhem</sub></td>
</tr>
</table>

## Requisitos

O jogo de desktop só precisa do [.NET 10 SDK](https://dotnet.microsoft.com/download). As outras
versões são opcionais:

| Versão | Projeto | MonoGame | O que instalar além do .NET |
|---|---|---|---|
| Desktop (Windows, Linux, macOS) | `src/PaddleGrandMaster` | DesktopGL 3.8.6.1 | Nada |
| Navegador | `src/PaddleGrandMaster.Web` | WebGL2 3.8.7-preview.1 (uma prévia) | Workload `wasm-tools` |
| Android 9 ou mais novo | `src/PaddleGrandMaster.Android` | Android 3.8.6.1 | Workload `android`, Android SDK e um JDK |

Os comandos estão em [Gerar as versões de navegador e Android](docs/03-how-to/README.pt-BR.md#gerar-as-versões-de-navegador-e-android).

## Como rodar

```bash
dotnet run --project src/PaddleGrandMaster
dotnet test
```

Na primeira compilação, o projeto restaura as ferramentas de conteúdo do MonoGame
(`.config/dotnet-tools.json`) e gera as fontes.

## Como jogar

| | Teclado | Mouse | Gamepad | Toque |
|---|---|---|---|---|
| Mover a raquete | W/S ou setas | Mover para cima e para baixo | Analógico esquerdo ou direcional | Dedo na metade esquerda |
| Menus | Setas, Enter, Esc | Passar o cursor, clicar, rolar a roda | Direcional, A, B | Botões na tela, ou dois toques na linha |
| Boost (com a barra cheia) | Espaço | Clique esquerdo | A ou X | Toque na metade direita |
| Pausar | Esc ou P | — | Start | Botão no alto |
| Tela cheia | F11 ou Alt+Enter | — | — | — |
| Screenshot | F2 | — | — | — |
| Gravar vídeo (precisa do ffmpeg) | F3 | — | — | — |

O controle é escolhido em **Opções**. O ângulo de saída depende do ponto da raquete onde a
bola bate: rebata com a ponta para mandar bolas anguladas. Cada rebatida enche a barra de
**boost** (rebater com a ponta enche mais); cheia, ative-a e sua próxima rebatida sai bem mais
rápida.

Nas compilações Debug, **F9** vence e **F10** perde a partida atual, o que ajuda a explorar
as etapas seguintes ([detalhes](docs/04-tournament/README.pt-BR.md#modo-debug)). Para
recomeçar a carreira, use **Reiniciar carreira** na tela do campeonato.

## Aprenda com o código

| Capítulo | O que você vai aprender |
|---|---|
| [1. Arquitetura](docs/01-architecture/README.pt-BR.md) | Camadas, a regra "o Core não conhece o MonoGame", padrões, comparação com aplicações corporativas |
| [2. A vida de um frame](docs/02-game-loop/README.pt-BR.md) | O game loop, passo de tempo fixo, entrada, cenas, colisão contínua |
| [3. Receitas](docs/03-how-to/README.pt-BR.md) | Criar uma tela, um texto, um idioma, uma opção, uma regra, um som; ajustar a dificuldade |
| [4. Design do campeonato](docs/04-tournament/README.pt-BR.md) | Etapas, rivais, chaveamento, troféu, modo debug e o salvamento por semente |
| [5. Áudio](docs/05-audio/README.pt-BR.md) | Como sons e música são sintetizados sem arquivos |

Regras garantidas pela compilação: warnings viram erros, sem implicit usings, tipos
anuláveis e **documentação XML obrigatória** em todo membro público.

## Contribuição e licença

Contribuições são bem-vindas: veja o [CONTRIBUTING](CONTRIBUTING.pt-BR.md). O código está
sob a [licença MIT](LICENSE).

## Créditos

Conceito original: [Paddle Grand Master: The World Circuit](https://github.com/cpzjunior/project-ideas/tree/main/game-concepts/beginner/paddle-grand-master-the-world-circuit), do repositório [project-ideas](https://github.com/cpzjunior/project-ideas).

Fontes: [Archivo Black](https://github.com/Omnibus-Type/ArchivoBlack) e Anonymous Pro
(Mark Simonson), ambas sob a SIL Open Font License (veja `src/PaddleGrandMaster/Content/Fonts`).
Música e efeitos sonoros: originais, gerados pelo código do jogo.
