namespace PaddleGrandMaster.Core;

/// <summary>
/// Every tunable number of a match. Quick matches build one from the player's choices and
/// tournament stages define their own, so the match logic itself never changes.
/// </summary>
/// <remarks>
/// It is a <c>record</c>, so variations are created with <c>with</c>:
/// <code>var rules = MatchRules.Default with { PointsPerSet = 7 };</code>
/// </remarks>
public sealed record MatchRules
{
    /// <summary>Standard rules: best of 3 sets, 5 points per set.</summary>
    public static MatchRules Default { get; } = new();

    /// <summary>Points needed to win a set.</summary>
    public int PointsPerSet { get; init; } = 5;

    /// <summary>Sets needed to win the match (2 means "best of 3").</summary>
    public int SetsToWin { get; init; } = 2;

    /// <summary>If true, a set only ends when the winner leads by at least 2 points.</summary>
    public bool WinByTwo { get; init; }

    /// <summary>Radius of each ball, in court units.</summary>
    public float BallRadius { get; init; } = 9f;

    /// <summary>Ball speed right after a serve (court units per second).</summary>
    public float BallServeSpeed { get; init; } = 430f;

    /// <summary>Speed added every time a paddle returns the ball, so rallies get tenser.</summary>
    public float BallSpeedIncreasePerHit { get; init; } = 40f;

    /// <summary>Upper limit for the ball speed.</summary>
    public float BallMaxSpeed { get; init; } = 1100f;

    /// <summary>Angle of the return when the ball hits the very edge of a paddle.</summary>
    public float MaxBounceAngleDegrees { get; init; } = 55f;

    /// <summary>Maximum random angle of a serve.</summary>
    public float MaxServeAngleDegrees { get; init; } = 25f;

    /// <summary>How many balls are in play at once (2 = "double ball" modifier).</summary>
    public int BallCount { get; init; } = 1;

    /// <summary>
    /// Vertical acceleration applied to the balls (court units per second squared).
    /// Zero means no gravity; positive values pull the ball down.
    /// </summary>
    public float Gravity { get; init; }

    /// <summary>If true, returns charge a boost meter; a full meter powers up one return.</summary>
    public bool BoostEnabled { get; init; } = true;

    /// <summary>Meter gained per return (the meter goes from 0 to 1).</summary>
    public float BoostPerHit { get; init; } = 0.2f;

    /// <summary>Extra meter for hitting with the paddle edge (scaled by how close to the edge).</summary>
    public float BoostEdgeBonus { get; init; } = 0.15f;

    /// <summary>Speed multiplier of a boosted return.</summary>
    public float BoostSpeedMultiplier { get; init; } = 1.5f;

    /// <summary>Thickness of each paddle.</summary>
    public float PaddleWidth { get; init; } = 18f;

    /// <summary>Length of each paddle at the start of every point.</summary>
    public float PaddleHeight { get; init; } = 110f;

    /// <summary>Fastest vertical speed a paddle can move.</summary>
    public float PaddleMaxSpeed { get; init; } = 640f;

    /// <summary>Distance from the court edge to the center of each paddle.</summary>
    public float PaddleInset { get; init; } = 56f;

    /// <summary>
    /// Fraction of its length a paddle loses every time it hits the ball (0 = never shrinks).
    /// Paddles recover their full length after each point.
    /// </summary>
    public float PaddleShrinkPerHit { get; init; }

    /// <summary>Smallest size a shrinking paddle can reach, as a fraction of <see cref="PaddleHeight"/>.</summary>
    public float PaddleMinScale { get; init; } = 0.5f;

    /// <summary>Seconds the ball waits at the center before a serve.</summary>
    public float ServeDelaySeconds { get; init; } = 1.0f;

    /// <summary>Seconds of pause after a point is scored.</summary>
    public float PointPauseSeconds { get; init; } = 1.1f;
}
