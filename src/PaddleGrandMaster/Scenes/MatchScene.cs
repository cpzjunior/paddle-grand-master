using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using PaddleGrandMaster.Audio;
using PaddleGrandMaster.Core;
using PaddleGrandMaster.Core.Controllers;
using PaddleGrandMaster.Core.Events;
using PaddleGrandMaster.Input;
using PaddleGrandMaster.Rendering;
using PaddleGrandMaster.Settings;
using PaddleGrandMaster.UI;
using NVector2 = System.Numerics.Vector2;

namespace PaddleGrandMaster.Scenes;

/// <summary>
/// Hosts one <see cref="Match"/>: feeds it controller commands, listens to its events for
/// sound and visual feedback, and draws it. The game rules live in Core, not here.
/// </summary>
public sealed class MatchScene : Scene
{
    private const float MaxDeltaSeconds = 1f / 30f;
    private const float SetOverAutoContinueSeconds = 4f;
    private const float FinishedDelaySeconds = 1.6f;
    private const int TrailLength = 8;
    private const int StarCount = 140;
    private const float BoostBarWidth = 150f;

    private readonly MatchSetup _setup;
    private readonly EventBus _events = new();
    private readonly Match _match;
    private readonly CpuController _cpu;
    private readonly Menu _pauseMenu;
    private readonly List<IDisposable> _subscriptions = new();
    private readonly Queue<Vector2>[] _trails;
    private readonly Random _effectsRandom = new();
    private readonly Vector3[] _stars;

    private IPaddleController _player = null!;
    private bool _paused;
    private float _shake;
    private float _leftFlash;
    private float _rightFlash;
    private float _finishedElapsed;
    private float _time;
    private MatchWon? _result;

    /// <summary>Creates the match described by the setup.</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="setup">Rules, opponent and what happens afterwards.</param>
    public MatchScene(GameServices services, MatchSetup setup)
        : base(services)
    {
        _setup = setup;
        _match = new Match(setup.Rules, Court.Default, _events, new Random());
        _cpu = new CpuController(setup.OpponentStyle, new Random());
        _stars = CreateStars(setup.Arena == ArenaStyle.Space ? StarCount : 0);
        _trails = new Queue<Vector2>[_match.Balls.Count];
        for (var i = 0; i < _trails.Length; i++)
        {
            _trails[i] = new Queue<Vector2>();
        }

        _pauseMenu = new Menu { Top = 320f, OnBack = Resume }
            .Add(new ButtonItem(() => Text.Get("pause.resume"), Resume))
            .Add(new ButtonItem(() => Text.Get("pause.options"), () => Services.Scenes.Switch(new OptionsScene(Services, this))))
            .Add(new ButtonItem(() => Text.Get("pause.quit"), () => Services.Scenes.Switch(new MainMenuScene(Services))));
    }

    /// <inheritdoc />
    public override bool PlaysMenuMusic => _paused;

    /// <inheritdoc />
    public override void Enter()
    {
        // Re-read on every entry: the player may have changed controls in pause → options.
        _player = PaddleControllerFactory.Create(Services.Settings.Control, Input);

        _subscriptions.Add(_events.Subscribe<BallServed>(_ => Services.Audio.Play(SoundCue.Serve)));
        _subscriptions.Add(_events.Subscribe<BallHitWall>(_ => Services.Audio.Play(SoundCue.WallHit)));
        _subscriptions.Add(_events.Subscribe<BallHitPaddle>(OnPaddleHit));
        _subscriptions.Add(_events.Subscribe<PointScored>(OnPointScored));
        _subscriptions.Add(_events.Subscribe<SetWon>(_ => Services.Audio.Play(SoundCue.SetWon)));
        _subscriptions.Add(_events.Subscribe<MatchWon>(OnMatchWon));
        _subscriptions.Add(_events.Subscribe<BoostReady>(ready =>
        {
            if (ready.Side == Side.Left)
            {
                Services.Audio.Play(SoundCue.BoostReady);
            }
        }));
    }

    /// <inheritdoc />
    public override void Exit()
    {
        foreach (var subscription in _subscriptions)
        {
            subscription.Dispose();
        }

        _subscriptions.Clear();
        Services.SetMouseVisible(true);
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        var dt = MathF.Min(deltaSeconds, MaxDeltaSeconds);
        _time += dt;
        Services.SetMouseVisible(_paused || Services.Settings.Control != ControlScheme.Mouse);

        if (_paused)
        {
            _pauseMenu.Update(Input, Services.Audio);
            return;
        }

        if ((Input.Pause || PauseButtonTapped()) && _match.Phase != MatchPhase.Finished)
        {
            Pause();
            return;
        }

        if (GameInfo.IsDebugBuild && _match.Phase != MatchPhase.Finished && (Input.DebugForceWin || Input.DebugForceLoss))
        {
            _match.ForceWin(Input.DebugForceWin ? Side.Left : Side.Right);
        }

        if (_match.Phase == MatchPhase.SetOver
            && (Input.Confirm || Input.LeftClicked || _match.PhaseElapsed > SetOverAutoContinueSeconds))
        {
            _match.ContinueToNextSet();
        }

        var leftCommand = _player.GetCommand(_match, Side.Left, dt);
        var rightCommand = _cpu.GetCommand(_match, Side.Right, dt);
        _match.Update(dt, leftCommand, rightCommand);

        if (_match.Phase == MatchPhase.Finished && _result is not null)
        {
            _finishedElapsed += dt;
            if (_finishedElapsed > FinishedDelaySeconds)
            {
                Services.Scenes.Switch(_setup.OnFinished(_result));
            }
        }

        UpdateEffects(dt);
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        var shake = _shake > 0f
            ? new Vector2(RandomSigned() * _shake, RandomSigned() * _shake)
            : Vector2.Zero;

        DrawStars(renderer);
        CourtDrawing.DrawBounds(renderer, shake);
        CourtDrawing.DrawCenterLine(renderer, shake);
        DrawScore(renderer);
        DrawPaddle(renderer, _match.GetPaddle(Side.Left), Services.PlayerColor, _leftFlash, shake, _match.IsBoostArmed(Side.Left));
        DrawPaddle(renderer, _match.GetPaddle(Side.Right), renderer.Theme.Opponent, _rightFlash, shake, _match.IsBoostArmed(Side.Right));
        DrawBalls(renderer, shake);
        DrawPhaseMessages(renderer);
        DrawTouchControls(renderer);

        if (GameInfo.IsDebugBuild)
        {
            renderer.DrawText(renderer.UiFont, Text.Get("debug.hint"), new Vector2(640f, 6f), renderer.Theme.Accent * 0.7f, TextAlign.Center, 0.55f);
        }

        if (_paused)
        {
            CourtDrawing.Dim(renderer);
            renderer.DrawText(renderer.TitleFont, Text.Get("pause.title"), new Vector2(640f, 180f), renderer.Theme.Text, TextAlign.Center, 0.8f);
            _pauseMenu.Draw(renderer);
        }
    }

    /// <summary>Sound, flash and a little shake; all grow with the ball speed.</summary>
    private void OnPaddleHit(BallHitPaddle hit)
    {
        var rules = _match.Rules;
        var speedRange = MathF.Max(1f, rules.BallMaxSpeed - rules.BallServeSpeed);
        var intensity = Math.Clamp((hit.Speed - rules.BallServeSpeed) / speedRange, 0f, 1f);
        var pan = hit.Side == Side.Left ? -0.5f : 0.5f;

        if (hit.Boosted)
        {
            Services.Audio.Play(SoundCue.BoostShot, pan: pan);
            Shake(7f);
        }
        else
        {
            // Higher pitch as the rally heats up: the audio tells the player the ball is getting faster.
            Services.Audio.Play(SoundCue.PaddleHit, pitch: intensity * 0.7f, pan: pan);
        }

        if (hit.Side == Side.Left)
        {
            _leftFlash = 1f;
        }
        else
        {
            _rightFlash = 1f;
        }

        Shake(1.5f + intensity * 4f);
    }

    /// <summary>Point sound and a stronger shake.</summary>
    private void OnPointScored(PointScored point)
    {
        if (point.Outcome == PointOutcome.Point)
        {
            Services.Audio.Play(SoundCue.Score);
        }

        Shake(9f);
    }

    /// <summary>Remembers the result; the scene switches after a short celebration.</summary>
    private void OnMatchWon(MatchWon result)
    {
        _result = result;
        Services.Audio.Play(SoundCue.MatchWon);
    }

    /// <summary>Starts a screen shake, unless motion effects are off.</summary>
    private void Shake(float strength)
    {
        if (Services.Settings.VisualEffects)
        {
            _shake = MathF.Max(_shake, strength);
        }
    }

    /// <summary>Opens the pause menu, unless the match is over or already paused.</summary>
    public void Pause()
    {
        if (_paused || _match.Phase == MatchPhase.Finished)
        {
            return;
        }

        _paused = true;
        _pauseMenu.Select(0);
        Services.Audio.Play(SoundCue.MenuBack);
    }

    /// <summary>True on the frame a finger taps the pause button.</summary>
    private bool PauseButtonTapped() => Input.Touches.Any(touch => touch.Started && TouchLayout.IsOnPause(touch.Position));

    /// <summary>The pause button and, when a finger moves the paddle, the boost button.</summary>
    private void DrawTouchControls(Renderer renderer)
    {
        var isTouchScheme = Services.Settings.Control == ControlScheme.Touch;
        if (!isTouchScheme && !Input.UsingTouch)
        {
            return;
        }

        var theme = renderer.Theme;
        renderer.FillCircle(TouchLayout.Pause, TouchLayout.PauseRadius, theme.CourtLine);
        renderer.FillRect(TouchLayout.Pause.X - 9f, TouchLayout.Pause.Y - 10f, 6f, 20f, theme.Text);
        renderer.FillRect(TouchLayout.Pause.X + 3f, TouchLayout.Pause.Y - 10f, 6f, 20f, theme.Text);

        if (!_match.Rules.BoostEnabled || !isTouchScheme)
        {
            return;
        }

        // Faint while charging, bright when it can be used: it sits over the court.
        var ready = _match.BoostMeter(Side.Left) >= 1f || _match.IsBoostArmed(Side.Left);
        var strength = ready ? 0.75f + 0.15f * MathF.Sin(_time * 10f) : 0.15f;
        renderer.FillCircle(TouchLayout.Boost, TouchLayout.BoostRadius, theme.Accent * strength);
        renderer.DrawTextCentered(renderer.UiFont, Text.Get("match.boostArmed"), TouchLayout.Boost, ready ? theme.Background : theme.TextDim, 0.6f);
    }

    /// <summary>Leaves the pause menu.</summary>
    private void Resume() => _paused = false;

    /// <summary>Fades the flashes and shake, and records the ball trails.</summary>
    private void UpdateEffects(float dt)
    {
        _shake = MathF.Max(0f, _shake - 30f * dt);
        _leftFlash = MathF.Max(0f, _leftFlash - 4f * dt);
        _rightFlash = MathF.Max(0f, _rightFlash - 4f * dt);

        for (var i = 0; i < _trails.Length; i++)
        {
            var trail = _trails[i];
            if (_match.Phase != MatchPhase.InPlay || !Services.Settings.VisualEffects)
            {
                trail.Clear();
                continue;
            }

            trail.Enqueue(ToXna(_match.Balls[i].Position));
            while (trail.Count > TrailLength)
            {
                trail.Dequeue();
            }
        }
    }

    /// <summary>Big score digits, names, set pips and the caption line.</summary>
    private void DrawScore(Renderer renderer)
    {
        var score = _match.Score;
        var theme = renderer.Theme;
        var playerColor = Services.PlayerColor;

        renderer.DrawText(renderer.ScoreFont, score.Points(Side.Left).ToString(Text.Culture), new Vector2(560f, 24f), playerColor * 0.85f, TextAlign.Right);
        renderer.DrawText(renderer.ScoreFont, score.Points(Side.Right).ToString(Text.Culture), new Vector2(720f, 24f), theme.Opponent * 0.85f);

        renderer.DrawText(renderer.UiFont, Text.Get("match.you"), new Vector2(40f, 24f), playerColor);
        renderer.DrawText(renderer.UiFont, _setup.OpponentName, new Vector2(1240f, 24f), theme.Opponent, TextAlign.Right);
        DrawSetPips(renderer, Side.Left, new Vector2(50f, 80f), 1f, playerColor);
        DrawSetPips(renderer, Side.Right, new Vector2(1230f, 80f), -1f, theme.Opponent);

        if (_match.Rules.BoostEnabled)
        {
            DrawBoostMeter(renderer, Side.Left, 40f, playerColor);
            DrawBoostMeter(renderer, Side.Right, 1240f - BoostBarWidth, theme.Opponent);
        }

        var maxSets = _match.Rules.SetsToWin * 2 - 1;
        var setLabel = Text.Format("match.set", Math.Min(score.CurrentSetNumber, maxSets));
        var footer = _setup.Caption is null ? setLabel : $"{_setup.Caption}  ·  {setLabel}";
        renderer.DrawText(renderer.UiFont, footer, new Vector2(640f, 684f), theme.TextDim, TextAlign.Center, 0.7f);
    }

    /// <summary>
    /// Boost bar under the names. Full: it pulses, and for the player a hint shows which key
    /// arms it. Armed: "BOOST!" until the next return.
    /// </summary>
    private void DrawBoostMeter(Renderer renderer, Side side, float x, Color color)
    {
        const float y = 100f;
        var theme = renderer.Theme;
        var meter = _match.BoostMeter(side);
        var armed = _match.IsBoostArmed(side);
        var full = meter >= 1f || armed;

        renderer.FillRect(x, y, BoostBarWidth, 10f, theme.CourtLine);
        var pulse = full ? 0.75f + 0.25f * MathF.Sin(_time * 10f) : 1f;
        var fillColor = full ? Color.Lerp(color, theme.Accent, 0.5f) * pulse : color * 0.8f;
        renderer.FillRect(x, y, BoostBarWidth * (armed ? 1f : meter), 10f, fillColor);

        var label = armed ? Text.Get("match.boostArmed")
            : meter >= 1f && side == Side.Left ? Text.Format("match.boostReady", Text.Get(BoostKeyHint()))
            : null;
        if (label is not null)
        {
            var labelX = side == Side.Left ? x : x + BoostBarWidth;
            var align = side == Side.Left ? TextAlign.Left : TextAlign.Right;
            renderer.DrawText(renderer.UiFont, label, new Vector2(labelX, y + 14f), theme.Accent, align, 0.6f);
        }
    }

    /// <summary>Translation key of the input that arms the boost for the current control scheme.</summary>
    private string BoostKeyHint() => Services.Settings.Control switch
    {
        ControlScheme.Mouse => "boost.key.mouse",
        ControlScheme.Gamepad => "boost.key.gamepad",
        ControlScheme.Touch => "boost.key.touch",
        _ => "boost.key.keyboard",
    };

    /// <summary>One circle per set needed to win; filled for each set already won.</summary>
    private void DrawSetPips(Renderer renderer, Side side, Vector2 start, float direction, Color color)
    {
        for (var i = 0; i < _match.Rules.SetsToWin; i++)
        {
            var center = start + new Vector2(direction * i * 26f, 0f);
            var won = _match.Score.SetsWon(side) > i;
            renderer.FillCircle(center, 8f, won ? color : renderer.Theme.CourtLine);
        }
    }

    /// <summary>A paddle; it flashes white right after hitting the ball and glows while its boost is armed.</summary>
    private void DrawPaddle(Renderer renderer, Paddle paddle, Color color, float flash, Vector2 offset, bool boostArmed)
    {
        if (boostArmed)
        {
            var glow = 0.5f + 0.3f * MathF.Sin(_time * 12f);
            renderer.FillRect(paddle.Left - 5f + offset.X, paddle.Top - 5f + offset.Y, paddle.Width + 10f, paddle.Height + 10f, renderer.Theme.Accent * glow);
        }

        var tint = Color.Lerp(color, Color.White, flash * 0.8f);
        renderer.FillRect(paddle.Left + offset.X, paddle.Top + offset.Y, paddle.Width, paddle.Height, tint);
    }

    /// <summary>Balls with fading trails; they blink while waiting for the serve.</summary>
    private void DrawBalls(Renderer renderer, Vector2 offset)
    {
        var phase = _match.Phase;
        var blinkVisible = (int)(_match.PhaseElapsed * 6f) % 2 == 0;
        var visible = phase == MatchPhase.InPlay || (phase == MatchPhase.Serving && blinkVisible);
        if (!visible)
        {
            return;
        }

        for (var i = 0; i < _match.Balls.Count; i++)
        {
            var ball = _match.Balls[i];
            var ballColor = ball.IsBoosted ? renderer.Theme.Accent : renderer.Theme.Ball;
            var trail = _trails[i];
            var index = 0;
            foreach (var position in trail)
            {
                var strength = (index + 1f) / (trail.Count + 1f);
                renderer.FillCircle(position + offset, ball.Radius * strength, ballColor * (0.25f * strength));
                index++;
            }

            renderer.FillCircle(ToXna(ball.Position) + offset, ball.Radius, ballColor);
        }
    }

    /// <summary>Texts that depend on the phase: set/match point, "Point!", set summary, final result.</summary>
    private void DrawPhaseMessages(Renderer renderer)
    {
        var score = _match.Score;
        var theme = renderer.Theme;

        switch (_match.Phase)
        {
            case MatchPhase.Serving:
                var pressure = score.IsMatchPoint(Side.Left) || score.IsMatchPoint(Side.Right) ? "match.matchPoint"
                    : score.IsSetPoint(Side.Left) || score.IsSetPoint(Side.Right) ? "match.setPoint"
                    : null;
                if (pressure is not null)
                {
                    renderer.DrawText(renderer.UiFont, Text.Get(pressure), new Vector2(640f, 560f), theme.Accent, TextAlign.Center);
                }

                break;

            case MatchPhase.PointScored when _match.LastScorer is { } scorer:
                var x = scorer == Side.Left ? 320f : 960f;
                var color = scorer == Side.Left ? Services.PlayerColor : theme.Opponent;
                renderer.DrawTextCentered(renderer.UiFont, Text.Get("match.point"), new Vector2(x, 360f), color);
                break;

            case MatchPhase.SetOver:
                DrawSetOverPanel(renderer);
                break;

            case MatchPhase.Finished when _result is not null:
                CourtDrawing.Dim(renderer, 0.4f);
                var won = _result.Winner == Side.Left;
                renderer.DrawTextCentered(
                    renderer.TitleFont,
                    Text.Get(won ? "result.won" : "result.lost"),
                    renderer.Center,
                    won ? Services.PlayerColor : theme.Opponent);
                break;
        }
    }

    /// <summary>Panel with the score of the set that just ended.</summary>
    private void DrawSetOverPanel(Renderer renderer)
    {
        var last = _match.Score.CompletedSets[^1];
        var playerWon = last.Winner == Side.Left;
        var theme = renderer.Theme;

        CourtDrawing.Dim(renderer, 0.55f);
        renderer.FillRect(340f, 230f, 600f, 260f, theme.Panel);

        var title = playerWon
            ? Text.Format("match.setWon", last.Number)
            : Text.Format("match.setLost", last.Number, _setup.OpponentName);
        renderer.DrawText(renderer.UiFont, title, new Vector2(640f, 260f), playerWon ? Services.PlayerColor : theme.Opponent, TextAlign.Center);
        renderer.DrawText(renderer.TitleFont, $"{last.LeftPoints} - {last.RightPoints}", new Vector2(640f, 310f), theme.Text, TextAlign.Center);
        renderer.DrawText(renderer.UiFont, Services.Hint("match.continue"), new Vector2(640f, 430f), theme.TextDim, TextAlign.Center, 0.75f);
    }

    /// <summary>Random star positions; Z holds each star's twinkle phase.</summary>
    private Vector3[] CreateStars(int count)
    {
        var stars = new Vector3[count];
        for (var i = 0; i < count; i++)
        {
            stars[i] = new Vector3(_effectsRandom.Next(0, 1280), _effectsRandom.Next(0, 720), (float)_effectsRandom.NextDouble() * MathF.PI * 2f);
        }

        return stars;
    }

    /// <summary>Space arena: small stars that twinkle slowly, behind everything else.</summary>
    private void DrawStars(Renderer renderer)
    {
        foreach (var star in _stars)
        {
            var twinkle = 0.35f + 0.35f * MathF.Sin(_time * 1.5f + star.Z);
            var size = star.Z > MathF.PI ? 2f : 3f;
            renderer.FillRect(star.X, star.Y, size, size, renderer.Theme.Text * twinkle);
        }
    }

    /// <summary>Random number between -1 and 1 (for the shake direction).</summary>
    private float RandomSigned() => (float)_effectsRandom.NextDouble() * 2f - 1f;

    /// <summary>Core uses System.Numerics vectors; MonoGame has its own Vector2 type.</summary>
    private static Vector2 ToXna(NVector2 vector) => new(vector.X, vector.Y);
}
