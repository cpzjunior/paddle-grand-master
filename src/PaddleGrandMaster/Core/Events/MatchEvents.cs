using System.Collections.Generic;

namespace PaddleGrandMaster.Core.Events;

/// <summary>The balls were launched.</summary>
/// <param name="Server">Who served.</param>
public sealed record BallServed(Side Server);

/// <summary>A paddle returned a ball.</summary>
/// <param name="Side">Whose paddle.</param>
/// <param name="Speed">Ball speed after the hit.</param>
/// <param name="Offset">Where the ball hit the paddle, from -1 (top edge) to 1 (bottom edge).</param>
/// <param name="Boosted">True if this return used the boost.</param>
public sealed record BallHitPaddle(Side Side, float Speed, float Offset, bool Boosted = false);

/// <summary>A side's boost meter just became full.</summary>
/// <param name="Side">Whose meter.</param>
public sealed record BoostReady(Side Side);

/// <summary>A side armed its boost: its next return will be boosted.</summary>
/// <param name="Side">Who armed it.</param>
public sealed record BoostArmed(Side Side);

/// <summary>A ball bounced on the top or bottom wall.</summary>
/// <param name="Speed">Ball speed at the bounce.</param>
public sealed record BallHitWall(float Speed);

/// <summary>A ball went into a goal.</summary>
/// <param name="Scorer">Who won the point.</param>
/// <param name="Outcome">Whether the point also closed a set or the match.</param>
public sealed record PointScored(Side Scorer, PointOutcome Outcome);

/// <summary>A set ended and the match continues.</summary>
/// <param name="Result">Final score of the set.</param>
/// <param name="LeftSets">Sets won by the left side so far.</param>
/// <param name="RightSets">Sets won by the right side so far.</param>
public sealed record SetWon(SetResult Result, int LeftSets, int RightSets);

/// <summary>The match is over.</summary>
/// <param name="Winner">Who won.</param>
/// <param name="Sets">Score of every set, in order.</param>
public sealed record MatchWon(Side Winner, IReadOnlyList<SetResult> Sets);
