using Microsoft.Xna.Framework;
using PaddleGrandMaster.Rendering;
using PaddleGrandMaster.Scenes.Tournament;
using PaddleGrandMaster.UI;

namespace PaddleGrandMaster.Scenes;

/// <summary>Title screen: tournament, quick match, options and quit.</summary>
public sealed class MainMenuScene : Scene
{
    private readonly Menu _menu;

    /// <summary>Builds the menu.</summary>
    /// <param name="services">Shared game services.</param>
    public MainMenuScene(GameServices services)
        : base(services)
    {
        _menu = new Menu { Top = 320f }
            .Add(new ButtonItem(() => Text.Get("menu.tournament"), OpenTournament))
            .Add(new ButtonItem(() => Text.Get("menu.quickMatch"), () => Services.Scenes.Switch(new QuickMatchScene(Services, this))))
            .Add(new ButtonItem(() => Text.Get("menu.options"), () => Services.Scenes.Switch(new OptionsScene(Services, this))))
            .Add(new ButtonItem(() => Text.Get("menu.quit"), Services.Quit));
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        Services.Backdrop.Update(deltaSeconds);
        _menu.Update(Input, Services.Audio);
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        Services.Backdrop.Draw(renderer);

        renderer.DrawText(renderer.TitleFont, GameInfo.Title, new Vector2(640f, 140f), renderer.Theme.Text, TextAlign.Center);
        renderer.DrawText(renderer.UiFont, Text.Get("menu.subtitle"), new Vector2(640f, 230f), renderer.Theme.Accent, TextAlign.Center);

        _menu.Draw(renderer);

        CourtDrawing.DrawFooter(renderer, Text.Get("menu.hint"));
        renderer.DrawText(renderer.UiFont, GameInfo.Version, new Vector2(1260f, 695f), renderer.Theme.TextDim * 0.6f, TextAlign.Right, 0.55f);
    }

    /// <summary>Goes to the stage list, or to the profile screen if the player has no profile yet.</summary>
    private void OpenTournament()
    {
        var tournament = new TournamentScene(Services, this);
        Services.Scenes.Switch(Services.Career.Profile is null
            ? new ProfileScene(Services, next: tournament, back: this)
            : tournament);
    }
}
