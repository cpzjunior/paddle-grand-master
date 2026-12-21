| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 2. A vida de um frame

Um jogo é um loop: **ler a entrada → atualizar o mundo → desenhar**, cerca de 60 vezes por
segundo. O MonoGame roda o loop; o jogo preenche cada etapa.

## Inicialização

1. O `Program.cs` cria o `PaddleGame` e chama `Run()`.
2. O construtor do `PaddleGame` configura a janela e o loop:
   `IsFixedTimeStep = true` com `TargetElapsedTime = 1/60 s`.
3. O MonoGame chama `LoadContent()`, que é o **composition root**: carrega settings e
   carreira, lê as traduções, sintetiza sons e música, carrega as fontes e monta o
   `GameServices`. A primeira cena é a de idioma na primeira execução e, depois, o menu
   principal.

## A cada frame

```mermaid
sequenceDiagram
    participant M as MonoGame
    participant G as PaddleGame
    participant I as InputState
    participant S as SceneManager
    participant Sc as Cena atual
    participant Mu as MusicService
    participant R as Renderer
    M->>G: Update(gameTime)
    G->>I: Update() (teclado, mouse, gamepad, texto)
    G->>S: Update(dt)
    S->>S: aplica a troca de cena pendente
    S->>Sc: Update(dt)
    G->>Mu: Update(dt, a cena toca música de menu?)
    M->>G: Draw(gameTime)
    G->>R: BeginFrame()
    G->>S: Draw(renderer)
    S->>Sc: Draw(renderer)
    G->>R: EndFrame() (escala para a janela)
```

### Por que um passo de tempo fixo?

Com `dt` fixo de 1/60 s, a bola anda exatamente a mesma distância a cada passo, em qualquer
computador. A física fica **determinística**: os testes conseguem repetir uma partida e
sempre obter o mesmo resultado.

### Por que "acabou de apertar" precisa de dois retratos

O `InputState` guarda o estado deste frame **e** do anterior. Uma tecla foi *pressionada*
só quando está apertada agora e estava solta antes. Sem isso, segurar Enter ativaria um
item de menu 60 vezes por segundo.

### Por que a troca de cena é adiada

O `SceneManager.Switch(proxima)` só guarda a próxima cena; a troca acontece no começo do
próximo update. Assim uma cena pode pedir a troca no meio do próprio `Update` sem ser
desmontada enquanto o código dela ainda está rodando.

## Dentro de uma partida

O `MatchScene.Update` faz, nesta ordem:

1. Verifica a pausa (Esc, P ou Start) e, nas compilações Debug, as teclas F9/F10 que forçam
   o resultado.
2. Pede um `PaddleCommand` a cada controle: o do jogador (teclado, mouse ou gamepad) e o da
   CPU. Os dois implementam `IPaddleController`.
3. Chama `Match.Update(dt, esquerda, direita)`. A partida move raquetes e bolas, aplica a
   gravidade quando a arena tem, resolve colisões, pontos e barras de boost, e **publica eventos**
   (`BallHitPaddle`, `PointScored`...).
4. Os handlers da cena tocam os sons e iniciam os efeitos visuais (brilho, tremor, rastro).
5. Quando a partida termina, pergunta ao `MatchSetup.OnFinished` qual é a próxima cena.

### Colisão contínua (*swept*) em uma figura

Uma bola rápida pode andar 20 unidades num passo, mais que a espessura da raquete.
Perguntar "a bola está dentro da raquete agora?" deixaria a bola atravessar (*tunneling*).
O `Match.TryBounce` pergunta **se o caminho cruzou a face da raquete durante o passo**, e onde.

```
 anterior ●───────────┼────────● próxima
                      │ ← face da raquete: cruzamento detectado, rebate aqui
```

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-095053.png" alt="Partida"><br><sub>Partida</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-095119.png" alt="Bola com boost"><br><sub>Bola com boost</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-095148.png" alt="Resultado da partida"><br><sub>Resultado da partida</sub></td>
</tr>
</table>

## Desenho

As cenas desenham numa **tela virtual fixa de 1280x720**. O `Renderer.EndFrame` escala essa
tela para a janela real, com faixas pretas quando as proporções são diferentes. A posição
do mouse passa por `Renderer.ScreenToVirtual`, então as cenas só pensam em coordenadas
virtuais.

Anterior: [1. Arquitetura](../01-architecture/README.pt-BR.md) · Próximo: [3. Receitas](../03-how-to/README.pt-BR.md)
