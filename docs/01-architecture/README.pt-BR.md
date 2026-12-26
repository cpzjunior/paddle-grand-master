| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 1. Arquitetura

Este capítulo explica **como o código está organizado e por quê**. Se você já trabalhou com
aplicações corporativas (DDD, Clean Architecture), muitas ideias vão parecer familiares.
Algumas são diferentes de propósito, porque jogos têm outras necessidades.

## A regra principal: o Core não conhece o MonoGame

```mermaid
flowchart TD
    Program --> PaddleGame
    PaddleGame -->|cria| Services[GameServices]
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
    subgraph Core [Core: C# puro, sem MonoGame]
        Match
        Scoreboard
        CpuController
        Tournament
        EventBus
    end
```

Tudo em `Core/` é C# puro. Ele usa `System.Numerics.Vector2`, nunca os tipos do MonoGame.
As setas só apontam **para dentro** do Core, nunca para fora.

Por que isso importa:

- **Testável.** Uma partida inteira roda dentro de um teste, em milissegundos, sem abrir
  janela (`MatchTests.Full_match_against_the_cpu_finishes_with_consistent_events`).
- **Reutilizável.** Partida rápida e partida de campeonato usam a mesma classe `Match`; só
  mudam as `MatchRules`.
- **Portável.** Se o próximo jogo da série usar outro framework, o Core vai junto.

## Pasta por pasta

| Pasta | O que fica lá | Equivalente corporativo |
|---|---|---|
| `Core/` | Regras da partida, física da bola, placar, CPU, regras de arena, barramento de eventos | Domínio |
| `Core/Tournament/` | Etapas, países, nomes dos rivais, chaveamento, progresso da carreira | Domínio (outro agregado) |
| `Scenes/` | Uma classe por tela, mais a máquina de estados das cenas | Aplicação / controllers |
| `Scenes/Tournament/` | Telas de perfil, lista de etapas, chaveamento e troféu | Aplicação |
| `UI/` | O componente `Menu`, usado por todas as telas | Componentes de interface |
| `Rendering/` | Desenho de formas e textos, temas de cores | Infraestrutura (saída) |
| `Input/` | Teclado, mouse, gamepad, toque e texto digitado | Infraestrutura (entrada) |
| `Platform/` | O que muda entre desktop, navegador e Android | Adaptadores (portas) |
| `Audio/`, `Audio/Music/` | Efeitos e música sintetizados por código | Infraestrutura |
| `Localization/` | Traduções lidas de `Content/Lang/*.json` | Infraestrutura |
| `Settings/` | Preferências e carreira salvas em JSON | Infraestrutura (persistência) |
| `PaddleGame.cs` | Cria e conecta tudo | Composition root (o `Program.cs` de uma API) |

O jogo tem um único projeto: as camadas são separadas por pasta e namespace, não por
assembly. Para um jogo deste tamanho isso basta e mantém a compilação simples.

## Um jogo, várias plataformas

`Platform/IGamePlatform.cs` lista tudo o que muda entre os sistemas: onde ficam os saves, se o
jogo pode fechar, se ele roda em uma janela, quais controles existem. As cenas fazem
perguntas ("posso sair?") e nunca verificam em que sistema estão.

| Projeto | Classe de plataforma | Saves | Fica de fora |
|---|---|---|---|
| `src/PaddleGrandMaster` | `DesktopPlatform` | Arquivos | — |
| `src/PaddleGrandMaster.Web` | `WebPlatform` | `localStorage` do navegador | Capturas, "Sair" |
| `src/PaddleGrandMaster.Android` | `AndroidPlatform` | Arquivos do aplicativo | Capturas, opções de janela |

Os projetos web e Android incluem os arquivos do projeto de desktop, em vez de referenciar uma
biblioteca, porque cada um compila com um pacote diferente do MonoGame.

Os controles de toque seguem a mesma ideia: `TouchPaddle` não conhece dispositivos, então os testes jogam com
dedos inventados, e `TouchLayout` diz onde fica cada coisa, tanto para o desenho quanto para a entrada. A
quadra é dividida em duas metades, em vez de ter botões pequenos, porque os olhos ficam na bola.

## O que muda em relação a uma aplicação corporativa

| Aplicação corporativa | Este jogo | Por quê |
|---|---|---|
| Requisições vêm e vão | Um **loop** roda 60 vezes por segundo | O mundo muda mesmo sem ninguém clicar |
| I/O assíncrono em todo lugar | Tudo é **síncrono** dentro de um frame | O frame precisa terminar em cerca de 16 ms, de forma previsível |
| Repositórios, ORMs | Um arquivo JSON por objeto (`JsonFileStore<T>`) | Poucos dados, todos locais |
| Serviços chamam uns aos outros | A partida **publica eventos**; os outros reagem | Adicionar uma reação nunca mexe na partida |
| Contêiner de injeção de dependência | Um **composition root** escrito à mão | Poucos serviços; a ligação explícita é mais fácil de seguir |

### E o ECS?

Um *Entity Component System* brilha quando existem milhares de objetos parecidos
(projéteis, partículas, unidades). Aqui são duas raquetes e uma ou duas bolas, então
algumas classes bem nomeadas são mais claras. O barramento de eventos já traz quase todo o
desacoplamento, sem a estrutura extra. Um próximo jogo da série, com muitos objetos, é um
lugar melhor para o ECS.

## Padrões, e onde encontrar cada um

| Padrão | Onde | Em uma frase |
|---|---|---|
| Máquina de estados | `Scenes/SceneManager.cs`, `Core/Match.cs` (`MatchPhase`) | Um estado por vez; as transições são explícitas |
| Observer / barramento de eventos | `Core/Events/` | Quem publica não conhece quem escuta |
| Strategy | `IPaddleController`: teclado, mouse, gamepad, CPU | Mesma interface, comportamentos intercambiáveis |
| Composition root | `PaddleGame.LoadContent` | Todos os serviços são criados num só lugar |
| Objetos de valor / records | `MatchRules`, `PaddleCommand`, `SetResult` | Dados imutáveis, alterados com `with` |
| Aleatoriedade com semente | `Bracket`, testes | Mesma semente, mesmo resultado: saves e testes reproduzíveis |

## Regras de qualidade garantidas pela compilação

Ficam em `Directory.Build.props` e `PaddleGrandMaster.csproj`:

- **Warnings viram erros** (`TreatWarningsAsErrors`).
- **Sem implicit usings**: cada arquivo declara o que usa.
- **Tipos de referência anuláveis**: o compilador aponta possíveis `null`.
- **Documentação XML obrigatória**: um tipo ou membro público sem `/// <summary>` quebra a
  compilação (warning `CS1591`). Os membros privados também são documentados, por convenção.

Próximo: [2. A vida de um frame](../02-game-loop/README.pt-BR.md)
