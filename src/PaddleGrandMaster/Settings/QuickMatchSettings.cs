using System;
using PaddleGrandMaster.Core;
using PaddleGrandMaster.Core.Controllers;

namespace PaddleGrandMaster.Settings;

/// <summary>Paddle length options.</summary>
public enum PaddleSize
{
    /// <summary>Short: harder to defend.</summary>
    Small,

    /// <summary>Standard length.</summary>
    Medium,

    /// <summary>Long: easier to defend.</summary>
    Large,
}

/// <summary>How far the paddles stand from the center line.</summary>
public enum PaddleDistance
{
    /// <summary>Right at the edges: the most time to react.</summary>
    Far,

    /// <summary>Standard position.</summary>
    Normal,

    /// <summary>Closer to the center: less time to react.</summary>
    Near,

    /// <summary>Very close to the center: pure reflexes.</summary>
    VeryNear,
}

/// <summary>Ball speed right after the serve.</summary>
public enum BallSpeed
{
    /// <summary>Slow serve.</summary>
    Slow,

    /// <summary>Standard serve.</summary>
    Normal,

    /// <summary>Fast serve.</summary>
    Fast,
}

/// <summary>How much faster the ball gets on every hit.</summary>
public enum BallAcceleration
{
    /// <summary>Constant speed.</summary>
    None,

    /// <summary>Gentle increase.</summary>
    Low,

    /// <summary>Standard increase.</summary>
    Normal,

    /// <summary>Rallies get frantic quickly.</summary>
    High,
}

/// <summary>Skill of the quick match opponent.</summary>
public enum CpuDifficulty
{
    /// <summary>See <see cref="CpuProfile.Rookie"/>.</summary>
    Rookie,

    /// <summary>See <see cref="CpuProfile.Challenger"/>.</summary>
    Challenger,

    /// <summary>See <see cref="CpuProfile.Master"/>.</summary>
    Master,
}

/// <summary>
/// Choices of the quick match screen. They only affect quick matches: tournament stages
/// have fixed rules, otherwise the championship could be trivialized.
/// </summary>
public sealed class QuickMatchSettings
{
    /// <summary>Smallest allowed value of <see cref="PointsPerSet"/>.</summary>
    public const int MinPointsPerSet = 3;

    /// <summary>Largest allowed value of <see cref="PointsPerSet"/>.</summary>
    public const int MaxPointsPerSet = 11;

    /// <summary>Points needed to win a set.</summary>
    public int PointsPerSet { get; set; } = 5;

    /// <summary>Sets needed to win (1 = single set, 2 = best of 3, 3 = best of 5).</summary>
    public int SetsToWin { get; set; } = 2;

    /// <summary>If true, sets need a two-point lead.</summary>
    public bool WinByTwo { get; set; }

    /// <summary>Paddle length.</summary>
    public PaddleSize PaddleSize { get; set; } = PaddleSize.Medium;

    /// <summary>Paddle distance from the center.</summary>
    public PaddleDistance PaddleDistance { get; set; } = PaddleDistance.Normal;

    /// <summary>Serve speed.</summary>
    public BallSpeed BallSpeed { get; set; } = BallSpeed.Normal;

    /// <summary>Speed gained per hit.</summary>
    public BallAcceleration Acceleration { get; set; } = BallAcceleration.Normal;

    /// <summary>Opponent skill.</summary>
    public CpuDifficulty Difficulty { get; set; } = CpuDifficulty.Challenger;

    /// <summary>Charged boost on or off.</summary>
    public bool Boost { get; set; } = true;

    /// <summary>Special rule (gravity, double ball, shrinking paddles).</summary>
    public ArenaModifier Modifier { get; set; } = ArenaModifier.None;

    /// <summary>Turns the menu choices into the numbers the match understands.</summary>
    public MatchRules ToRules()
    {
        var defaults = MatchRules.Default;
        var rules = defaults with
        {
            PointsPerSet = PointsPerSet,
            SetsToWin = SetsToWin,
            WinByTwo = WinByTwo,
            BoostEnabled = Boost,
            PaddleHeight = PaddleSize switch
            {
                PaddleSize.Small => 80f,
                PaddleSize.Large => 150f,
                _ => defaults.PaddleHeight,
            },
            PaddleInset = PaddleDistance switch
            {
                PaddleDistance.Far => 36f,
                PaddleDistance.Near => 150f,
                PaddleDistance.VeryNear => 260f,
                _ => defaults.PaddleInset,
            },
            BallServeSpeed = BallSpeed switch
            {
                BallSpeed.Slow => 330f,
                BallSpeed.Fast => 560f,
                _ => defaults.BallServeSpeed,
            },
            BallSpeedIncreasePerHit = Acceleration switch
            {
                BallAcceleration.None => 0f,
                BallAcceleration.Low => 20f,
                BallAcceleration.High => 70f,
                _ => defaults.BallSpeedIncreasePerHit,
            },
        };

        return ArenaModifiers.Apply(rules, Modifier);
    }

    /// <summary>The CPU personality for the chosen difficulty.</summary>
    public CpuProfile ToCpuProfile() => Difficulty switch
    {
        CpuDifficulty.Rookie => CpuProfile.Rookie,
        CpuDifficulty.Master => CpuProfile.Master,
        _ => CpuProfile.Challenger,
    };

    /// <summary>Brings every value back into its valid range.</summary>
    public void Sanitize()
    {
        PointsPerSet = Math.Clamp(PointsPerSet, MinPointsPerSet, MaxPointsPerSet);
        SetsToWin = Math.Clamp(SetsToWin, 1, 3);
        PaddleSize = Enum.IsDefined(PaddleSize) ? PaddleSize : PaddleSize.Medium;
        PaddleDistance = Enum.IsDefined(PaddleDistance) ? PaddleDistance : PaddleDistance.Normal;
        BallSpeed = Enum.IsDefined(BallSpeed) ? BallSpeed : BallSpeed.Normal;
        Acceleration = Enum.IsDefined(Acceleration) ? Acceleration : BallAcceleration.Normal;
        Difficulty = Enum.IsDefined(Difficulty) ? Difficulty : CpuDifficulty.Challenger;
        Modifier = Enum.IsDefined(Modifier) ? Modifier : ArenaModifier.None;
    }
}
