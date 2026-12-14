using System;

namespace PaddleGrandMaster.Core.Controllers;

/// <summary>
/// Computer opponent. It "thinks" only every <see cref="CpuProfile.ReactionTime"/> seconds
/// and makes deliberate mistakes, which is what makes it beatable and human-like.
/// </summary>
public sealed class CpuController : IPaddleController
{
    private readonly CpuProfile _profile;
    private readonly Random _random;
    private float _decisionTimer;
    private float _aimError;
    private float _edgeOffset;
    private float? _targetY;
    private Ball? _trackedBall;

    /// <summary>Creates a CPU with a given personality.</summary>
    /// <param name="profile">Its style and skill.</param>
    /// <param name="random">Source of its mistakes; pass a seeded one for repeatable tests.</param>
    public CpuController(CpuProfile profile, Random random)
    {
        _profile = profile;
        _random = random;
    }

    /// <inheritdoc />
    public PaddleCommand GetCommand(IMatchView match, Side side, float deltaSeconds)
    {
        var paddle = match.GetPaddle(side);
        var incoming = match.Phase == MatchPhase.InPlay ? FindMostUrgentBall(match, paddle) : null;

        if (incoming is not null && !ReferenceEquals(incoming, _trackedBall))
        {
            StartTracking(match, paddle, incoming);
        }
        else if (incoming is null)
        {
            _trackedBall = null;
        }

        _decisionTimer -= deltaSeconds;
        if (_decisionTimer <= 0f || _targetY is null)
        {
            _decisionTimer = _profile.ReactionTime;
            _targetY = incoming is null
                ? match.Court.CenterY
                : EstimateIntercept(match, paddle, incoming) + _aimError - _edgeOffset;
        }

        // Arms the boost as soon as it can use it on an incoming ball.
        var useBoost = _profile.UsesBoost && incoming is not null && match.BoostMeter(side) >= 1f && !match.IsBoostArmed(side);
        return PaddleCommand.MoveTo(_targetY.Value, _profile.SpeedScale) with { UseBoost = useBoost };
    }

    /// <summary>
    /// A new ball is coming: roll fresh mistakes and wait the reaction time before committing.
    /// </summary>
    private void StartTracking(IMatchView match, Paddle paddle, Ball ball)
    {
        _trackedBall = ball;
        _decisionTimer = _profile.ReactionTime;

        // Faster balls are harder to read: the error grows with the ball's speed.
        var speedFactor = MathF.Max(1f, ball.Speed / match.Rules.BallServeSpeed);
        _aimError = RandomSigned() * _profile.AimError * speedFactor;

        // Aiming for the edge: the paddle stands off-center so the ball leaves at a sharp angle.
        _edgeOffset = MathF.Sign(RandomSigned()) * _profile.EdgeBias * paddle.Height * 0.4f;
    }

    /// <summary>Among the balls moving toward this paddle, picks the one that will arrive first.</summary>
    private static Ball? FindMostUrgentBall(IMatchView match, Paddle paddle)
    {
        Ball? best = null;
        var bestTime = float.MaxValue;
        var towardPaddle = -paddle.Side.OutwardDirection();

        foreach (var ball in match.Balls)
        {
            if (MathF.Sign(ball.Velocity.X) != towardPaddle)
            {
                continue;
            }

            var time = MathF.Abs((paddle.FaceX - ball.Position.X) / ball.Velocity.X);
            if (time < bestTime)
            {
                bestTime = time;
                best = ball;
            }
        }

        return best;
    }

    /// <summary>Where the CPU believes the ball will meet its paddle.</summary>
    private float EstimateIntercept(IMatchView match, Paddle paddle, Ball ball)
    {
        if (!_profile.PredictsBounces)
        {
            return ball.Position.Y;
        }

        // Ball center at the moment of contact sits one radius in front of the paddle face.
        var targetX = paddle.FaceX + paddle.Side.OutwardDirection() * ball.Radius;
        return Trajectory.PredictY(ball.Position, ball.Velocity, ball.Radius, targetX, match.Court.Height, match.Rules.Gravity);
    }

    /// <summary>Random number between -1 and 1.</summary>
    private float RandomSigned() => (float)_random.NextDouble() * 2f - 1f;
}
