using System.Numerics;

namespace PaddleGrandMaster.Core;

/// <summary>A ball in play. Only the <see cref="Match"/> (and tests) can move it.</summary>
public sealed class Ball
{
    /// <summary>Creates a stopped ball.</summary>
    /// <param name="radius">Radius in court units.</param>
    public Ball(float radius)
    {
        Radius = radius;
    }

    /// <summary>Radius in court units.</summary>
    public float Radius { get; }

    /// <summary>Center of the ball.</summary>
    public Vector2 Position { get; internal set; }

    /// <summary>Velocity in court units per second.</summary>
    public Vector2 Velocity { get; internal set; }

    /// <summary>Length of <see cref="Velocity"/>.</summary>
    public float Speed => Velocity.Length();
}
