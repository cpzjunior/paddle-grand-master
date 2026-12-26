using System;
using Microsoft.Xna.Framework;
using PaddleGrandMaster.Core.Tournament;
using PaddleGrandMaster.Rendering;
using PaddleGrandMaster.UI;

namespace PaddleGrandMaster.Scenes.Tournament;

/// <summary>Stage list: shows which stages are locked, won or in progress, and opens their brackets.</summary>
public sealed class TournamentScene : Scene
{
    private readonly IScene _back;
    private readonly Menu _menu;
    private readonly Menu _confirmResetMenu;
    private readonly TournamentStage[] _stages = Enum.GetValues<TournamentStage>();
    private bool _confirmingReset;

    /// <summary>Builds one row per stage plus profile and back.</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="back">Scene shown when going back.</param>
    public TournamentScene(GameServices services, IScene back)
        : base(services)
    {
        _back = back;
        var career = services.Career;
        _menu = new Menu { Top = 190f, Width = 820f, RowHeight = 50f, OnBack = () => Services.Scenes.Switch(_back) };

        foreach (var stage in _stages)
        {
            _menu.Add(new ButtonItem(
                () => TournamentText.StageName(Text, stage),
                () => OpenStage(stage),
                () => StatusText(stage),
                () => career.IsUnlocked(stage)));
        }

        _menu.Add(new ButtonItem(() => Text.Get("tournament.editProfile"), () => Services.Scenes.Switch(new ProfileScene(Services, this, this))))
             .Add(new ButtonItem(() => Text.Get("tournament.reset"), AskToReset))
             .Add(new ButtonItem(() => Text.Get("tournament.back"), () => Services.Scenes.Switch(_back)));

        // Destructive action: a second menu asks for confirmation, with "Cancel" selected by default.
        _confirmResetMenu = new Menu { Top = 400f, Width = 520f, OnBack = CancelReset }
            .Add(new ButtonItem(() => Text.Get("tournament.resetNo"), CancelReset))
            .Add(new ButtonItem(() => Text.Get("tournament.resetYes"), ConfirmReset));
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        Services.Backdrop.Update(deltaSeconds);
        if (_confirmingReset)
        {
            _confirmResetMenu.Update(Input, Services.Audio);
            return;
        }

        _menu.Update(Input, Services.Audio);
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        Services.Backdrop.Draw(renderer);
        CourtDrawing.DrawTitle(renderer, Text.Get("tournament.title"), 50f);

        if (Services.Career.Profile is { } profile)
        {
            var line = $"{profile.Name}  ·  {TournamentText.CountryName(Text, profile.CountryCode)}";
            renderer.DrawText(renderer.UiFont, line, new Vector2(640f, 140f), Services.PlayerColor, TextAlign.Center);
        }

        _menu.Draw(renderer);

        if (_menu.SelectedIndex < _stages.Length)
        {
            var stage = _stages[_menu.SelectedIndex];
            var description = Services.Career.IsUnlocked(stage)
                ? Text.Get($"stage.{stage}.description")
                : Text.Get("tournament.unlockHint");
            CourtDrawing.DrawFooter(renderer, description, 600f);
        }

        CourtDrawing.DrawFooter(renderer, Services.Hint("menu.hint"));

        if (_confirmingReset)
        {
            DrawResetConfirmation(renderer);
        }
    }

    /// <summary>Dims the screen and shows the confirmation question over it.</summary>
    private void DrawResetConfirmation(Renderer renderer)
    {
        CourtDrawing.Dim(renderer, 0.7f);
        renderer.FillRect(240f, 260f, 800f, 270f, renderer.Theme.Panel);
        renderer.DrawText(renderer.UiFont, Text.Get("tournament.reset"), new Vector2(640f, 285f), renderer.Theme.Accent, TextAlign.Center);
        renderer.DrawText(renderer.UiFont, Text.Get("tournament.resetConfirm"), new Vector2(640f, 335f), renderer.Theme.Text, TextAlign.Center, 0.8f);
        _confirmResetMenu.Draw(renderer);
    }

    /// <summary>Opens the confirmation, with "Cancel" highlighted.</summary>
    private void AskToReset()
    {
        _confirmResetMenu.Select(0);
        _confirmingReset = true;
    }

    /// <summary>Closes the confirmation without changing anything.</summary>
    private void CancelReset() => _confirmingReset = false;

    /// <summary>Erases titles and progress, saves, and closes the confirmation.</summary>
    private void ConfirmReset()
    {
        Services.Career.ResetProgress();
        Services.SaveCareer();
        _confirmingReset = false;
        _menu.Select(0);
    }

    /// <summary>Right-hand text of a stage row.</summary>
    private string? StatusText(TournamentStage stage)
    {
        var career = Services.Career;
        if (!career.IsUnlocked(stage))
        {
            return Text.Get("tournament.locked");
        }

        if (career.CurrentRun?.Stage == stage)
        {
            return Text.Get("tournament.inProgress");
        }

        return career.HasTitle(stage) ? Text.Get("tournament.titleWon") : string.Empty;
    }

    /// <summary>Resumes or draws the bracket of a stage and shows it.</summary>
    private void OpenStage(TournamentStage stage)
    {
        var bracket = Services.Career.OpenStage(stage, GameServices.NewSeed());
        Services.SaveCareer();
        Services.Scenes.Switch(new BracketScene(Services, bracket, this));
    }
}
