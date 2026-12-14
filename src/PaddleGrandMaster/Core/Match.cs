using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using PaddleGrandMaster.Core.Events;

namespace PaddleGrandMaster.Core;

/// <summary>The moments a match goes through, in order.</summary>
public enum MatchPhase
{
    /// <summary>The balls wait at the center before being launched.</summary>
    Serving,

    /// <summary>The balls are moving; points can be scored.</summary>
    InPlay,

    /// <summary>Short pause after a point.</summary>
    PointScored,

    /// <summary>A set ended; waits for <see cref="Match.ContinueToNextSet"/>.</summary>
    SetOver,

    /// <summary>Someone won; nothing moves anymore.</summary>
    Finished,
}

/// <summary>
/// Read-only view of a match, given to controllers (player and CPU) and to the renderer.
/// Exposing an interface instead of <see cref="Match"/> keeps them from changing the game state.
/// </summary>
public interface IMatchView
{
    /// <summary>Size of the field.</summary>
    Court Court { get; }

    /// <summary>Rules this match is played with.</summary>
    MatchRules Rules { get; }

    /// <summary>All balls (usually one; two with the "double ball" modifier).</summary>
    IReadOnlyList<Ball> Balls { get; }

    /// <summary>Current phase.</summary>
    MatchPhase Phase { get; }

    /// <summary>Points and sets.</summary>
    Scoreboard Score { get; }

    /// <summary>Returns the paddle of a side.</summary>
    /// <param name="side">Which side.</param>
    Paddle GetPaddle(Side side);

    /// <summary>Boost meter of a side, from 0 (empty) to 1 (full).</summary>
    /// <param name="side">Which side.</param>
    float BoostMeter(Side side);

    /// <summary>True if the side's next return will be boosted.</summary>
    /// <param name="side">Which side.</param>
    bool IsBoostArmed(Side side);
}

/// <summary>
/// The rules of a single match, advanced in small fixed time steps by <see cref="Update"/>.
/// Pure C#: no MonoGame, so it is fully unit-testable and reusable by quick matches and
/// tournaments alike. Things that happen (hits, points...) are announced through an
/// <see cref="IEventBus"/> instead of calling audio or graphics code directly.
/// </summary>
public sealed class Match : IMatchView
{
    private readonly IEventBus _events;
    private readonly Random _random;
    private readonly Paddle _left;
    private readonly Paddle _right;
    private readonly Ball[] _balls;
    private readonly float[] _boostMeter = new float[2];
    private readonly bool[] _boostArmed = new bool[2];
    private float _phaseTimer;

    /// <summary>Creates a match, already in the <see cref="MatchPhase.Serving"/> phase.</summary>
    /// <param name="rules">Scoring, speeds and modifiers.</param>
    /// <param name="court">Field size.</param>
    /// <param name="events">Where match events are published.</param>
    /// <param name="random">Source of randomness for serve angles; pass a seeded one for repeatable tests.</param>
    /// <param name="firstServer">Who serves first.</param>
    public Match(MatchRules rules, Court court, IEventBus events, Random random, Side firstServer = Side.Left)
    {
        Rules = rules;
        Court = court;
        _events = events;
        _random = random;
        Server = firstServer;
        Score = new Scoreboard(rules);
        _balls = Enumerable.Range(0, Math.Max(1, rules.BallCount)).Select(_ => new Ball(rules.BallRadius)).ToArray();

        var leftX = rules.PaddleInset;
        var rightX = court.Width - rules.PaddleInset;
        _left = new Paddle(Side.Left, leftX, court.CenterY, rules.PaddleWidth, rules.PaddleHeight, rules.PaddleMaxSpeed);
        _right = new Paddle(Side.Right, rightX, court.CenterY, rules.PaddleWidth, rules.PaddleHeight, rules.PaddleMaxSpeed);

        BeginServe();
    }

    /// <inheritdoc />
    public Court Court { get; }

    /// <inheritdoc />
    public MatchRules Rules { get; }

    /// <inheritdoc />
    public IReadOnlyList<Ball> Balls => _balls;

    /// <inheritdoc />
    public Scoreboard Score { get; }

    /// <inheritdoc />
    public MatchPhase Phase { get; private set; }

    /// <summary>Who serves next (alternates after every point).</summary>
    public Side Server { get; private set; }

    /// <summary>Who scored the last point, or null before the first one.</summary>
    public Side? LastScorer { get; private set; }

    /// <summary>Seconds spent in the current phase (useful for blinking texts and timeouts).</summary>
    public float PhaseElapsed { get; private set; }

    /// <inheritdoc />
    public Paddle GetPaddle(Side side) => side == Side.Left ? _left : _right;

    /// <inheritdoc />
    public float BoostMeter(Side side) => _boostMeter[(int)side];

    /// <inheritdoc />
    public bool IsBoostArmed(Side side) => _boostArmed[(int)side];

    /// <summary>Advances the match by one time step.</summary>
    /// <param name="deltaSeconds">Duration of the step; the game uses a fixed 1/60 s.</param>
    /// <param name="leftCommand">What the left controller wants this step.</param>
    /// <param name="rightCommand">What the right controller wants this step.</param>
    public void Update(float deltaSeconds, PaddleCommand leftCommand, PaddleCommand rightCommand)
    {
        if (Phase == MatchPhase.Finished || deltaSeconds <= 0f)
        {
            return;
        }

        PhaseElapsed += deltaSeconds;
        _left.Apply(leftCommand, deltaSeconds, Court.Height);
        _right.Apply(rightCommand, deltaSeconds, Court.Height);
        TryArmBoost(Side.Left, leftCommand.UseBoost);
        TryArmBoost(Side.Right, rightCommand.UseBoost);

        switch (Phase)
        {
            case MatchPhase.Serving:
                _phaseTimer -= deltaSeconds;
                if (_phaseTimer <= 0f)
                {
                    Launch();
                }

                break;

            case MatchPhase.InPlay:
                foreach (var ball in _balls)
                {
                    // A point resets every ball, so stop as soon as one is scored.
                    if (StepBall(ball, deltaSeconds))
                    {
                        break;
                    }
                }

                break;

            case MatchPhase.PointScored:
                _phaseTimer -= deltaSeconds;
                if (_phaseTimer <= 0f)
                {
                    BeginServe();
                }

                break;
        }
    }

    /// <summary>Leaves the <see cref="MatchPhase.SetOver"/> pause and serves the first point of the next set.</summary>
    public void ContinueToNextSet()
    {
        if (Phase == MatchPhase.SetOver)
        {
            BeginServe();
        }
    }

    /// <summary>
    /// Debug helper: gives one side every remaining point until the match ends. The usual
    /// events (<see cref="PointScored"/>, <see cref="SetWon"/>, <see cref="MatchWon"/>) are
    /// published, so the rest of the game reacts exactly as in a real match.
    /// </summary>
    /// <param name="winner">Side that wins the match.</param>
    public void ForceWin(Side winner)
    {
        while (Phase != MatchPhase.Finished)
        {
            AwardPoint(winner);
        }
    }

    /// <summary>Arms the boost when the controller asks for it and the meter is full.</summary>
    private void TryArmBoost(Side side, bool requested)
    {
        var index = (int)side;
        if (!requested || !Rules.BoostEnabled || _boostArmed[index] || _boostMeter[index] < 1f)
        {
            return;
        }

        _boostArmed[index] = true;
        _boostMeter[index] = 0f;
        _events.Publish(new BoostArmed(side));
    }

    /// <summary>
    /// Gives meter for a normal return: a base amount plus a bonus for hitting near the edge,
    /// which rewards the riskier, sharper shots.
    /// </summary>
    private void ChargeBoost(Side side, float offset)
    {
        if (!Rules.BoostEnabled)
        {
            return;
        }

        var index = (int)side;
        var before = _boostMeter[index];
        _boostMeter[index] = MathF.Min(1f, before + Rules.BoostPerHit + MathF.Abs(offset) * Rules.BoostEdgeBonus);
        if (before < 1f && _boostMeter[index] >= 1f)
        {
            _events.Publish(new BoostReady(side));
        }
    }

    /// <summary>Changes phase and restarts the phase clocks.</summary>
    private void SetPhase(MatchPhase phase, float timer = 0f)
    {
        Phase = phase;
        PhaseElapsed = 0f;
        _phaseTimer = timer;
    }

    /// <summary>Prepares a serve: balls centered, paddles at full length.</summary>
    private void BeginServe()
    {
        CenterBalls();
        _left.RestoreHeight();
        _right.RestoreHeight();
        SetPhase(MatchPhase.Serving, Rules.ServeDelaySeconds);
    }

    /// <summary>Stops every ball at the center of the court.</summary>
    private void CenterBalls()
    {
        foreach (var ball in _balls)
        {
            ball.Position = new Vector2(Court.CenterX, Court.CenterY);
            ball.Velocity = Vector2.Zero;
            ball.IsBoosted = false;
        }
    }

    /// <summary>
    /// Launches the balls. The first goes toward the receiver; with two balls, the second
    /// goes the other way with a mirrored angle, so both players get one.
    /// </summary>
    private void Launch()
    {
        var maxAngle = DegreesToRadians(Rules.MaxServeAngleDegrees);
        var angle = ((float)_random.NextDouble() * 2f - 1f) * maxAngle;
        var direction = Server.OutwardDirection();

        for (var i = 0; i < _balls.Length; i++)
        {
            var sign = i % 2 == 0 ? 1f : -1f;
            _balls[i].Velocity = new Vector2(direction * sign * MathF.Cos(angle), sign * MathF.Sin(angle)) * Rules.BallServeSpeed;
        }

        SetPhase(MatchPhase.InPlay);
        _events.Publish(new BallServed(Server));
    }

    /// <summary>Moves one ball, resolving walls, paddles and goals.</summary>
    /// <returns>True if the ball went into a goal (a point was scored).</returns>
    private bool StepBall(Ball ball, float deltaSeconds)
    {
        var radius = ball.Radius;
        var previous = ball.Position;
        var velocity = ball.Velocity;
        velocity.Y += Rules.Gravity * deltaSeconds;
        var next = previous + velocity * deltaSeconds;

        // Top and bottom walls: reflect.
        if (next.Y - radius < 0f)
        {
            next.Y = radius + (radius - next.Y);
            velocity.Y = MathF.Abs(velocity.Y);
            _events.Publish(new BallHitWall(velocity.Length()));
        }
        else if (next.Y + radius > Court.Height)
        {
            next.Y = (Court.Height - radius) - (next.Y + radius - Court.Height);
            velocity.Y = -MathF.Abs(velocity.Y);
            _events.Publish(new BallHitWall(velocity.Length()));
        }

        // Paddles: swept test so fast balls never tunnel through.
        if (velocity.X < 0f)
        {
            TryBounce(ball, _left, previous, ref next, ref velocity);
        }
        else if (velocity.X > 0f)
        {
            TryBounce(ball, _right, previous, ref next, ref velocity);
        }

        ball.Position = next;
        ball.Velocity = velocity;

        if (next.X + radius < 0f)
        {
            AwardPoint(Side.Right);
            return true;
        }

        if (next.X - radius > Court.Width)
        {
            AwardPoint(Side.Left);
            return true;
        }

        return false;
    }

    /// <summary>
    /// Swept collision: instead of checking whether the ball overlaps the paddle after moving
    /// (which fails for fast balls), checks whether its path crossed the paddle face this step.
    /// </summary>
    private void TryBounce(Ball ball, Paddle paddle, Vector2 previous, ref Vector2 next, ref Vector2 velocity)
    {
        var radius = ball.Radius;
        var direction = paddle.Side.OutwardDirection();

        // Leading edge of the ball, on the side that faces the paddle.
        var previousEdge = previous.X - direction * radius;
        var nextEdge = next.X - direction * radius;
        var face = paddle.FaceX;

        var crossedFace = direction > 0f
            ? previousEdge >= face && nextEdge < face
            : previousEdge <= face && nextEdge > face;

        if (!crossedFace)
        {
            return;
        }

        // Where along this step the crossing happened (0 = start, 1 = end), and the Y at that moment.
        var t = (previousEdge - face) / (previousEdge - nextEdge);
        var yAtFace = previous.Y + (next.Y - previous.Y) * t;

        if (yAtFace + radius < paddle.Top || yAtFace - radius > paddle.Bottom)
        {
            return;
        }

        // The farther from the paddle center, the steeper the return: this is the player's main skill.
        var offset = Math.Clamp((yAtFace - paddle.Y) / (paddle.Height / 2f + radius), -1f, 1f);
        var angle = offset * DegreesToRadians(Rules.MaxBounceAngleDegrees);

        // A boosted ball comes back to its normal speed: the boost lasts a single crossing.
        var incomingSpeed = ball.IsBoosted ? ball.SpeedBeforeBoost : velocity.Length();
        var speed = MathF.Min(incomingSpeed + Rules.BallSpeedIncreasePerHit, Rules.BallMaxSpeed);
        ball.IsBoosted = false;

        var boosted = _boostArmed[(int)paddle.Side];
        if (boosted)
        {
            _boostArmed[(int)paddle.Side] = false;
            ball.SpeedBeforeBoost = speed;
            ball.IsBoosted = true;
            speed *= Rules.BoostSpeedMultiplier;
        }
        else
        {
            ChargeBoost(paddle.Side, offset);
        }

        velocity = new Vector2(direction * MathF.Cos(angle), MathF.Sin(angle)) * speed;

        var clampedY = Math.Clamp(yAtFace, radius, Court.Height - radius);
        next = new Vector2(face + direction * radius, clampedY);

        if (Rules.PaddleShrinkPerHit > 0f)
        {
            paddle.Shrink(Rules.PaddleShrinkPerHit, Rules.PaddleMinScale);
        }

        _events.Publish(new BallHitPaddle(paddle.Side, speed, offset, boosted));
    }

    /// <summary>Updates the score and decides what comes next: another serve, a set break or the end.</summary>
    private void AwardPoint(Side scorer)
    {
        LastScorer = scorer;
        var outcome = Score.AwardPoint(scorer);
        Server = Server.Opponent();
        CenterBalls();

        _events.Publish(new PointScored(scorer, outcome));

        switch (outcome)
        {
            case PointOutcome.MatchWon:
                SetPhase(MatchPhase.Finished);
                _events.Publish(new MatchWon(scorer, Score.CompletedSets.ToArray()));
                break;

            case PointOutcome.SetWon:
                SetPhase(MatchPhase.SetOver);
                _events.Publish(new SetWon(Score.CompletedSets[^1], Score.SetsWon(Side.Left), Score.SetsWon(Side.Right)));
                break;

            default:
                SetPhase(MatchPhase.PointScored, Rules.PointPauseSeconds);
                break;
        }
    }

    /// <summary>Converts degrees (easier to tune) to radians (what MathF expects).</summary>
    private static float DegreesToRadians(float degrees) => degrees * MathF.PI / 180f;
}
