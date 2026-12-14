using System;

namespace PaddleGrandMaster.Core;

/// <summary>Special rules that change how a match feels. Used by quick matches and by alien rivals.</summary>
public enum ArenaModifier
{
    /// <summary>Classic rules.</summary>
    None,

    /// <summary>The balls fall in curves, as if the arena had strong gravity.</summary>
    Gravity,

    /// <summary>Two balls at once.</summary>
    MultiBall,

    /// <summary>Paddles get shorter with every hit until the point ends.</summary>
    ShrinkingPaddles,

    /// <summary>Double ball and strong gravity together: the final boss's arena.</summary>
    Chaos,
}

/// <summary>Turns an <see cref="ArenaModifier"/> into concrete <see cref="MatchRules"/> values.</summary>
public static class ArenaModifiers
{
    /// <summary>Downward acceleration used by <see cref="ArenaModifier.Gravity"/>.</summary>
    public const float GravityStrength = 320f;

    /// <summary>Fraction of the paddle lost per hit with <see cref="ArenaModifier.ShrinkingPaddles"/>.</summary>
    public const float ShrinkPerHit = 0.07f;

    /// <summary>Returns a copy of the rules with the modifier applied.</summary>
    /// <param name="rules">Base rules.</param>
    /// <param name="modifier">Modifier to apply.</param>
    public static MatchRules Apply(MatchRules rules, ArenaModifier modifier) => modifier switch
    {
        ArenaModifier.None => rules,
        ArenaModifier.Gravity => rules with { Gravity = GravityStrength },
        ArenaModifier.MultiBall => rules with { BallCount = 2 },
        ArenaModifier.ShrinkingPaddles => rules with { PaddleShrinkPerHit = ShrinkPerHit },
        ArenaModifier.Chaos => rules with { BallCount = 2, Gravity = GravityStrength },
        _ => throw new ArgumentOutOfRangeException(nameof(modifier), modifier, "Unknown modifier."),
    };
}
