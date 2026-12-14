using System;

namespace PaddleGrandMaster.Core.Controllers;

/// <summary>
/// Personality of a CPU opponent. Mixing these values creates rivals with different styles:
/// a fast but sloppy one, a slow but precise one, one that aims for sharp angles...
/// </summary>
/// <param name="Id">Identifier, useful for logs and tests.</param>
/// <param name="ReactionTime">Seconds between decisions; also the delay before reacting to a new incoming ball.</param>
/// <param name="SpeedScale">Fraction of the paddle's max speed the CPU uses.</param>
/// <param name="AimError">Random error (court units) in its estimate of where a slow ball will arrive; grows with ball speed.</param>
/// <param name="PredictsBounces">If true, calculates where the ball will arrive after wall bounces; otherwise just follows the ball.</param>
/// <param name="EdgeBias">0 to 1: how much it tries to hit with the paddle edge to send sharp, hard-to-return angles.</param>
/// <param name="UsesBoost">If true, arms its boost whenever the meter is full and a ball is coming.</param>
public sealed record CpuProfile(
    string Id,
    float ReactionTime,
    float SpeedScale,
    float AimError,
    bool PredictsBounces,
    float EdgeBias = 0f,
    bool UsesBoost = true)
{
    /// <summary>Beginner: slow, imprecise, only follows the ball. Meant to be beaten by first-time players.</summary>
    public static CpuProfile Rookie { get; } = new("rookie", 0.36f, 0.55f, 58f, false, UsesBoost: false);

    /// <summary>Intermediate: predicts bounces, misses fast balls now and then.</summary>
    public static CpuProfile Challenger { get; } = new("challenger", 0.18f, 0.80f, 34f, true, 0.15f);

    /// <summary>Expert: quick and precise, and likes sharp angles.</summary>
    public static CpuProfile Master { get; } = new("master", 0.10f, 1.0f, 26f, true, 0.35f);

    /// <summary>
    /// A rough 1-100 strength estimate, used to decide matches between two CPUs in a
    /// tournament bracket without simulating them.
    /// </summary>
    public int Rating
    {
        get
        {
            var score = (0.35f - ReactionTime) * 160f
                + SpeedScale * 45f
                + (60f - AimError) * 0.8f
                + (PredictsBounces ? 10f : 0f)
                + EdgeBias * 12f;
            // The raw score goes from about -25 (weakest beginner) to 140 (strongest alien);
            // map it to 1-100 so that ratings never saturate and always keep the order.
            return Math.Clamp((int)MathF.Round((score + 25f) / 165f * 100f), 1, 100);
        }
    }
}
