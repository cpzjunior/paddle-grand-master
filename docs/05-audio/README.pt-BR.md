| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 5. Áudio: sons e música sem arquivos de áudio

O jogo não tem nenhum `.wav` ou `.mp3`. Todo som é **sintetizado por código** quando o jogo
abre e entregue ao MonoGame como um `SoundEffect`.

## Como um som é feito

Som é uma lista de números (*amostras*), dezenas de milhares por segundo, que descrevem
como o alto-falante se move. O `ToneGenerator` escreve esses números:

1. **Oscilador:** uma onda que se repete. A onda *quadrada* soa áspera (o fliperama
   clássico); a *triangular* soa suave, mais parecida com uma flauta.
2. **Envelope:** o volume do som ao longo do tempo. Subir rápido evita estalos; o
   decaimento dá o "blip".
3. **PCM 16 bits:** cada amostra vira um número entre -32768 e 32767, o formato que o
   MonoGame toca.

O som da rebatida fica mais agudo conforme a bola acelera: o áudio avisa o jogador que a
disputa está esquentando.

## A música

A pasta `Audio/Music/` tem um sintetizador pequeno:

- `Song` e `Note` descrevem a música como dados (altura, início, duração, instrumento).
- `MenuTheme` é a partitura: 16 compassos a 110 BPM, acordes Dó - Lá menor - Fá - Sol e uma
  parte do meio contrastante.
- `SongRenderer` transforma a partitura em amostras: melodia, acordes quebrados, baixo e um
  bumbo suave e, no fim, um filtro passa-baixa leve.

### Regras que deixam a música agradável por horas

| Regra | Por quê | Verificado por |
|---|---|---|
| Melodia só em Dó Ré Mi Sol Lá (escala pentatônica) | Nenhuma nota dissonante | `MusicTests` |
| Nada acima de Sol5 (784 Hz) | Agudos cansam o ouvido | `MusicTests` |
| Ondas triangulares e filtro passa-baixa | Timbre suave, sem aspereza | — |
| Pausas e uma parte sem bateria | O ouvido descansa | — |
| Pico em 0,55; música a 60% do volume dos efeitos | Nunca mais alta que o jogo | `MusicTests` (pico) |

O `MusicService` toca em loop com fade: toca nos menus, some durante as partidas e continua
de onde parou.

Anterior: [4. Design do campeonato](../04-tournament/README.pt-BR.md) · Voltar ao [README](../../README.pt-BR.md)
