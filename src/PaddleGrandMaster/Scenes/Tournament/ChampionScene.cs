using System;
using Microsoft.Xna.Framework;
using PaddleGrandMaster.Audio;
using PaddleGrandMaster.Core.Tournament;
using PaddleGrandMaster.Rendering;
using PaddleGrandMaster.UI;

namespace PaddleGrandMaster.Scenes.Tournament;

/// <summary>
/// Trophy ceremony after winning a stage: a trophy, falling confetti and a message.
/// Offers to continue to the next stage; after the last stage, only the main menu.
/// </summary>
public sealed class ChampionScene : Scene
{
    private const int ConfettiCount = 90;
    private static readonly Color Gold = new(250, 196, 60);

    private readonly TournamentStage _stage;
    private readonly TournamentStage? _nextStage;
    private readonly IScene _tournamentScene;
    private readonly Menu _menu;
    private readonly Confetto[] _confetti = new Confetto[ConfettiCount];
    private readonly Random _random = new();
    private float _time;

    /// <summary>One piece of confetti.</summary>
    private struct Confetto
    {
        public Vector2 Position;
        public float FallSpeed;
        public float SwayPhase;
        public Color Color;
    }

    /// <summary>Prepares the ceremony.</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="stage">Stage that was just won.</param>
    /// <param name="tournamentScene">Stage list, used by the next bracket's "back" button.</param>
    public ChampionScene(GameServices services, TournamentStage stage, IScene tournamentScene)
        : base(services)
    {
        _stage = stage;
        _tournamentScene = tournamentScene;
        var next = stage + 1;
        _nextStage = Enum.IsDefined(next) ? next : null;

        _menu = new Menu { Top = 560f, Width = 700f, RowHeight = 52f, OnBack = GoToMainMenu };
        if (_nextStage is not null)
        {
            // Short label on purpose: long stage names would overflow the button.
            _menu.Add(new ButtonItem(() => Text.Get("champion.continue"), ContinueToNextStage));
        }

        _menu.Add(new ButtonItem(() => Text.Get("result.menu"), GoToMainMenu));

        for (var i = 0; i < _confetti.Length; i++)
        {
            _confetti[i] = NewConfetto(randomHeight: true);
        }
    }

    /// <summary>A short fanfare when the ceremony starts.</summary>
    public override void Enter() => Services.Audio.Play(SoundCue.SetWon);

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        _time += deltaSeconds;
        _menu.Update(Input, Services.Audio);

        if (!Services.Settings.VisualEffects)
        {
            return;
        }

        for (var i = 0; i < _confetti.Length; i++)
        {
            _confetti[i].Position.Y += _confetti[i].FallSpeed * deltaSeconds;
            if (_confetti[i].Position.Y > 730f)
            {
                _confetti[i] = NewConfetto(randomHeight: false);
            }
        }
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        var theme = renderer.Theme;

        if (Services.Settings.VisualEffects)
        {
            DrawConfetti(renderer);
        }

        renderer.DrawText(renderer.TitleFont, Text.Get("champion.title"), new Vector2(640f, 24f), Gold, TextAlign.Center);
        DrawTrophy(renderer, new Vector2(640f, 140f));

        var stageLine = Text.Format("bracket.champion", TournamentText.StageName(Text, _stage));
        renderer.DrawText(renderer.UiFont, stageLine, new Vector2(640f, 392f), theme.Accent, TextAlign.Center);

        var name = Services.Career.Profile?.Name ?? string.Empty;
        renderer.DrawText(renderer.TitleFont, name, new Vector2(640f, 430f), Services.PlayerColor, TextAlign.Center, 0.6f);

        var message = _nextStage is { } next
            ? Text.Format("bracket.unlocked", TournamentText.StageName(Text, next))
            : Text.Get("champion.final");
        renderer.DrawText(renderer.UiFont, message, new Vector2(640f, 505f), theme.Text, TextAlign.Center, 0.85f);

        _menu.Draw(renderer);
    }

    /// <summary>
    /// A trophy built only from rectangles and circles: handles, cup, stem and base.
    /// Order matters: later shapes are drawn on top of earlier ones.
    /// </summary>
    private void DrawTrophy(Renderer renderer, Vector2 top)
    {
        var background = renderer.Theme.Background;
        var cx = top.X;
        var y = top.Y;

        // Gentle floating motion.
        y += MathF.Sin(_time * 2f) * 4f;

        // Handles: a gold ring on each side (gold disc with a background-colored hole).
        foreach (var side in new[] { -1f, 1f })
        {
            var handle = new Vector2(cx + side * 72f, y + 48f);
            renderer.FillCircle(handle, 30f, Gold);
            renderer.FillCircle(handle, 17f, background);
        }

        // Cup: a rectangle with a half circle underneath, plus the rim.
        renderer.FillRect(cx - 62f, y, 124f, 70f, Gold);
        renderer.FillCircle(new Vector2(cx, y + 68f), 62f, Gold);
        renderer.FillRect(cx - 74f, y - 10f, 148f, 14f, Gold);

        // Highlight, so it looks shiny.
        renderer.FillRect(cx - 40f, y + 12f, 10f, 70f, Color.White * 0.35f);

        // Stem and two-step base.
        renderer.FillRect(cx - 12f, y + 126f, 24f, 46f, Gold);
        renderer.FillRect(cx - 52f, y + 172f, 104f, 16f, Gold);
        renderer.FillRect(cx - 68f, y + 188f, 136f, 20f, Gold * 0.8f);
    }

    /// <summary>Small rectangles swaying left and right as they fall.</summary>
    private void DrawConfetti(Renderer renderer)
    {
        foreach (var piece in _confetti)
        {
            var sway = MathF.Sin(_time * 3f + piece.SwayPhase) * 12f;
            renderer.FillRect(piece.Position.X + sway, piece.Position.Y, 6f, 10f, piece.Color);
        }
    }

    /// <summary>Creates a piece of confetti above the screen (or anywhere, for the first frame).</summary>
    private Confetto NewConfetto(bool randomHeight)
    {
        var colors = new[] { Gold, Services.PlayerColor, Services.Renderer.Theme.Opponent, Services.Renderer.Theme.Accent, Color.White };
        return new Confetto
        {
            Position = new Vector2(_random.Next(0, 1280), randomHeight ? _random.Next(-720, 720) : _random.Next(-60, -10)),
            FallSpeed = 60f + (float)_random.NextDouble() * 90f,
            SwayPhase = (float)_random.NextDouble() * MathF.PI * 2f,
            Color = colors[_random.Next(colors.Length)] * 0.85f,
        };
    }

    /// <summary>Opens the bracket of the stage just unlocked.</summary>
    private void ContinueToNextStage()
    {
        if (_nextStage is not { } next)
        {
            return;
        }

        var bracket = Services.Career.OpenStage(next, GameServices.NewSeed());
        Services.SaveCareer();
        Services.Scenes.Switch(new BracketScene(Services, bracket, _tournamentScene));
    }

    /// <summary>Returns to the title screen.</summary>
    private void GoToMainMenu() => Services.Scenes.Switch(new MainMenuScene(Services));
}
