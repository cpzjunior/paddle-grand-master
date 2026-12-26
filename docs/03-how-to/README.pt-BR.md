| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 3. Receitas

Passo a passo das mudanças mais comuns, com os arquivos envolvidos em cada uma.
Os comentários do código ficam em inglês, como no resto do projeto.

## Criar uma tela (cena)

1. Crie `Scenes/MinhaCena.cs` herdando de `Scene`.
2. Monte um `Menu` no construtor e receba a cena para onde voltar.
3. Implemente `Update` (chamando `_menu.Update(Input, Services.Audio)`) e `Draw`.
4. Abra a tela a partir de outra cena: `Services.Scenes.Switch(new MinhaCena(Services, this));`

```csharp
/// <summary>Example screen with a single button.</summary>
public sealed class MinhaCena : Scene
{
    private readonly Menu _menu;

    /// <summary>Builds the menu.</summary>
    public MinhaCena(GameServices services, IScene voltar)
        : base(services)
    {
        _menu = new Menu { OnBack = () => Services.Scenes.Switch(voltar) }
            .Add(new ButtonItem(() => Text.Get("options.back"), () => Services.Scenes.Switch(voltar)));
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds) => _menu.Update(Input, Services.Audio);

    /// <inheritdoc />
    public override void Draw(Renderer renderer) => _menu.Draw(renderer);
}
```

## Adicionar um texto traduzido

1. Adicione a chave em **todos** os arquivos de `Content/Lang/` (`en`, `pt-BR`, `es`, `it`, `de`).
2. Use: `Text.Get("minha.chave")`, ou `Text.Format("minha.chave", valor)` para textos com `{0}`.
3. Rode `dotnet test`. Ele falha se faltar a chave em algum idioma ou se algum texto usar
   um caractere que as fontes não desenham (só o Latin-1 está incluído).
4. Prefira textos curtos: as linhas de menu e os botões têm largura fixa.

## Adicionar um idioma

1. Copie `Content/Lang/en.json` para `Content/Lang/{codigo}.json` e traduza os valores.
2. Registre o idioma em `Localization/LanguageCatalog.cs` (`All` e, se quiser, `FromCulture`).
3. Se o idioma precisar de caracteres fora do Latin-1, acrescente uma `CharacterRegion` nos
   arquivos `.spritefont` de `Content/Fonts/` e use uma fonte que tenha esses caracteres.

## Adicionar uma opção

1. Crie a propriedade em `Settings/GameSettings.cs` e limite o valor em `Sanitize`.
2. Crie um método em `Scenes/GameServices.cs` que altera, aplica e salva.
3. Adicione uma linha em `Scenes/OptionsScene.cs` (`ChoiceItem`, `SliderItem` ou `ButtonItem`).
4. Adicione o rótulo nos arquivos de tradução.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261222-075530.png" alt="Opções"><br><sub>Opções</sub></td>
</tr>
</table>

## Adicionar uma regra de arena

1. Acrescente um valor ao `ArenaModifier` em `Core/ArenaModifier.cs`.
2. Traduza esse valor em `MatchRules` no `ArenaModifiers.Apply`. Se o efeito precisar de
   comportamento novo, crie uma regra em `MatchRules` e implemente em `Core/Match.cs`.
3. Adicione `modifier.{Nome}` nos arquivos de tradução. Ele aparece sozinho na tela de
   partida rápida.
4. Para usar a regra no Torneio Universal, coloque-a no array `AlienModifiers` em
   `Core/Tournament/Stages.cs` (do rival mais fraco ao chefe).
5. Escreva um teste em `ModifierTests.cs`.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261222-075533.png" alt="Partida rápida configurável"><br><sub>Partida rápida configurável</sub></td>
<td align="center"><img src="../media/images/screenshot-20261222-075633.png" alt="Regra da arena: Gravidade forte"><br><sub>Regra da arena: Gravidade forte</sub></td>
</tr>
</table>

## Ajustar a dificuldade de uma etapa

Tudo fica em `Core/Tournament/Stages.cs`:

- `StageCatalog.Get` define a **física** de cada etapa: velocidade e aceleração da bola,
  tamanho das raquetes e distância até o centro, número de sets.
- `StageCatalog.Bands` define os **rivais**: a faixa de tempo de reação, velocidade, erro de
  mira, previsão do quique e mira na ponta, do rival mais fraco ao mais forte.

Uma boa forma de conferir uma mudança é pôr "jogadores de referência" da CPU
(`CpuProfile.Rookie`, `Challenger`, `Master`) para disputar muitas partidas contra os rivais
da etapa num pequeno programa de console, contando as vitórias. Foi assim que os valores
atuais foram escolhidos.

## Criar uma nova personalidade de CPU

Crie um `CpuProfile` com outros valores. Por exemplo, um "paredão" que reage tarde, mas
quase nunca erra bola lenta:

```csharp
var paredao = new CpuProfile("wall", ReactionTime: 0.3f, SpeedScale: 1f, AimError: 5f, PredictsBounces: true);
```

## Adicionar um efeito sonoro

1. Acrescente um valor ao `SoundCue` em `Audio/AudioService.cs`.
2. Sintetize o som no construtor do `AudioService` com `ToneGenerator.Generate`.
3. Toque onde fizer sentido, normalmente num handler de evento da partida:
   `Services.Audio.Play(SoundCue.MeuSom);`

## Mudar a música

O `Audio/Music/MenuTheme.cs` é a partitura: acordes, melodia e bateria como listas de notas.
Mude as notas, rode o jogo e escute. Os `MusicTests` protegem as regras de conforto (nada
acima de Sol5, melodia na escala pentatônica).

## Capturar screenshots e vídeo

Os dois funcionam em builds Debug e Release. Screenshots vão para `Imagens/Paddle Grand Master/`
e vídeos para `Vídeos/Paddle Grand Master/`.

- **F2** salva um PNG da tela virtual de 1280x720, sem as barras pretas, seja qual for o
  tamanho da janela.
- **F3** inicia e para uma gravação MP4 (H.264, 60 fps). Um ponto vermelho piscando aparece
  na janela durante a gravação; ele não entra no vídeo.

Uma mensagem curta no rodapé da janela confirma que cada captura foi salva, ou
explica uma falha (ffmpeg não encontrado, arquivo não salvo). Como o ponto vermelho, ela é
desenhada só na janela e nunca aparece nas screenshots nem nos vídeos.

A gravação precisa do [ffmpeg](https://ffmpeg.org) no `PATH` (no Windows:
`winget install Gyan.FFmpeg` e reabra o terminal). Sem ele, F3 não faz nada.

Como funciona (`Rendering/FrameCapture.cs`): depois de `Renderer.EndFrame`, o frame continua
no `RenderTarget2D` do renderer. A screenshot chama `SaveAsPng` nele; o gravador o copia com
`GetData` e escreve os pixels brutos na entrada padrão de um processo `ffmpeg`, que os
codifica. Pontos importantes:

- O vídeo sai sem som: o MonoGame não expõe a mixagem de áudio. Use o OBS Studio quando um
  trailer precisar de som.
- Ler a GPU a cada frame custa alguns milissegundos, e o jogo espera se o ffmpeg atrasar.
  Nenhum frame é perdido, mas numa máquina lenta o jogo fica mais lento durante a gravação.
- Fechar o jogo encerra a gravação e ainda deixa um arquivo que toca normalmente.

> **Nota:** os vídeos não têm som. O MonoGame não expõe a mixagem de áudio, então o gravador do jogo (F3) captura só a imagem.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261222-075527.png" alt="Menu principal"><br><sub>Menu principal</sub></td>
<td align="center"><a href="../media/videos/video-20261222-075735.mp4"><img src="../media/images/screenshot-20261222-075749.png" alt="Quartas do Circuito Regional"></a><br><sub>▶ Quartas do Circuito Regional</sub></td>
</tr>
</table>

## Gerar as versões de navegador e Android

As duas compilam os mesmos arquivos do jogo de desktop; cada projeto só acrescenta um ponto de
entrada e uma classe de plataforma. Elas não estão na solution, porque precisam de ferramentas
extras e o jogo de desktop não.

### Navegador

**Usa:** o projeto `src/PaddleGrandMaster.Web`, o .NET compilado para WebAssembly e uma prévia do
MonoGame, a primeira com suporte à web.

**Instale**, só uma vez (o `dotnet-serve` é um pequeno servidor web para testar):

```bash
dotnet workload restore src/PaddleGrandMaster.Web/PaddleGrandMaster.Web.csproj
dotnet tool install -g dotnet-serve
```

**Gere e teste:**

```bash
dotnet publish src/PaddleGrandMaster.Web -c Release -o artifacts/web
dotnet serve -d artifacts/web/wwwroot -p 8080
```

Abra `http://localhost:8080`. Abrir o `index.html` direto do disco não funciona. Para publicar,
envie o conteúdo de `artifacts/web/wwwroot` para o itch.io ou o GitHub Pages como está. Os saves
ficam no navegador do jogador.

### Android

**Usa:** o projeto `src/PaddleGrandMaster.Android`, o MonoGame estável, o Android SDK e um JDK. O Visual
Studio não é necessário.

**Instale**, só uma vez. O segundo comando baixa o Android SDK e o JDK para `C:\android` e aceita
as licenças do Android; os dois últimos dizem ao build onde eles estão. No Linux e no macOS, troque
as pastas e defina as duas variáveis no seu shell.

```powershell
dotnet workload install android
dotnet build src/PaddleGrandMaster.Android -t:InstallAndroidDependencies -f net10.0-android "-p:AndroidSdkDirectory=C:\android\sdk" "-p:JavaSdkDirectory=C:\android\jdk" -p:AcceptAndroidSDKLicenses=True
[Environment]::SetEnvironmentVariable('ANDROID_HOME', 'C:\android\sdk', 'User')
[Environment]::SetEnvironmentVariable('JAVA_HOME', 'C:\android\jdk', 'User')
```

Depois, abra um novo terminal. Se você usa o Visual Studio, a carga de trabalho "Desenvolvimento de
interface do usuário de aplicativo multiplataforma do .NET" substitui este passo.

**Gere e teste**, com um celular conectado (depuração USB ligada) ou um emulador aberto:

```bash
dotnet build src/PaddleGrandMaster.Android -t:Run
```

Para ter um `.apk` e copiar para o celular, use `./scripts/publish.ps1 -Android`
([Publicar uma release](#publicar-uma-release)).

Para atender outro sistema, implemente `Platform/IGamePlatform.cs` em um projeto como esses.

## Publicar uma release

`scripts/publish.ps1` gera os pacotes que os jogadores baixam. Ele roda no PowerShell 7.4+
(Windows, Linux ou macOS):

1. Mude a versão em **dois** lugares: `<Version>` no `PaddleGrandMaster.csproj` e
   `GameInfo.Version` (mostrada no menu). O script para se os dois não baterem.
2. Rode `./scripts/publish.ps1` na raiz do repositório. Ele roda os testes, publica um build
   Release autocontido por sistema (o jogador não precisa do .NET) e empacota cada um em
   `artifacts/release/<versão>/`.
3. Crie a tag `v<versão>` (por exemplo `v1.2.0`) no GitHub e anexe os pacotes na release.

O padrão são todos os sistemas desktop que o MonoGame suporta: Windows, Linux e macOS, cada um
em x64 e ARM64. Escolha menos com `-Runtimes win-x64, linux-x64`. Builds Release não têm as
teclas de debug (F9/F10). Os pacotes de Windows são `.zip`; os de Linux e macOS são `.tar.gz`,
que guarda a permissão de executar o jogo. O build de macOS não é notarizado pela Apple, então
na primeira abertura o jogador precisa autorizá-lo nos ajustes de privacidade e segurança do
sistema.

O script vem da skill e encontra sozinho o projeto, o nome e a versão. `-Web` acrescenta a
versão de navegador em `.zip` e `-Android` acrescenta um `.apk`, assinado com a chave de debug
do computador que o gera: o celular só atualiza o jogo se o `.apk` novo tiver a mesma chave.

Anterior: [2. A vida de um frame](../02-game-loop/README.pt-BR.md) · Próximo: [4. Design do campeonato](../04-tournament/README.pt-BR.md)
