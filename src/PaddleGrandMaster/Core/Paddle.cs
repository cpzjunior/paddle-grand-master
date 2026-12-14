using System;

namespace PaddleGrandMaster.Core;

/// <summary>A paddle that slides vertically on its side of the court.</summary>
public sealed class Paddle
{
    /// <summary>Creates a paddle centered at the given position.</summary>
    /// <param name="side">Side of the court it defends.</param>
    /// <param name="centerX">Fixed horizontal position of its center.</param>
    /// <param name="centerY">Initial vertical position of its center.</param>
    /// <param name="width">Thickness.</param>
    /// <param name="height">Full (unshrunk) length.</param>
    /// <param name="maxSpeed">Fastest vertical speed, in court units per second.</param>
    public Paddle(Side side, float centerX, float centerY, float width, float height, float maxSpeed)
    {
        Side = side;
        X = centerX;
        Y = centerY;
        Width = width;
        BaseHeight = height;
        Height = height;
        MaxSpeed = maxSpeed;
    }

    /// <summary>Side of the court this paddle defends.</summary>
    public Side Side { get; }

    /// <summary>Center X (never changes).</summary>
    public float X { get; }

    /// <summary>Center Y.</summary>
    public float Y { get; private set; }

    /// <summary>Thickness.</summary>
    public float Width { get; }

    /// <summary>Full length, restored at the start of every point.</summary>
    public float BaseHeight { get; }

    /// <summary>Current length (smaller than <see cref="BaseHeight"/> when shrinking is on).</summary>
    public float Height { get; private set; }

    /// <summary>Fastest vertical speed.</summary>
    public float MaxSpeed { get; }

    /// <summary>Vertical speed achieved in the last update (units per second).</summary>
    public float Velocity { get; private set; }

    /// <summary>Y of the top edge.</summary>
    public float Top => Y - Height / 2f;

    /// <summary>Y of the bottom edge.</summary>
    public float Bottom => Y + Height / 2f;

    /// <summary>X of the left edge.</summary>
    public float Left => X - Width / 2f;

    /// <summary>X of the right edge.</summary>
    public float Right => X + Width / 2f;

    /// <summary>The edge that faces the center of the court, where the ball bounces.</summary>
    public float FaceX => Side == Side.Left ? Right : Left;

    /// <summary>Moves the paddle according to a controller command, respecting speed and court limits.</summary>
    /// <param name="command">What the controller wants.</param>
    /// <param name="deltaSeconds">Duration of this step.</param>
    /// <param name="courtHeight">Height of the court, used to keep the paddle inside it.</param>
    public void Apply(PaddleCommand command, float deltaSeconds, float courtHeight)
    {
        var maxStep = MaxSpeed * Math.Clamp(command.SpeedScale, 0f, 2f) * deltaSeconds;

        var delta = command.Mode switch
        {
            PaddleCommandMode.Velocity => Math.Clamp(command.Value, -1f, 1f) * maxStep,
            PaddleCommandMode.Target => Math.Clamp(command.Value - Y, -maxStep, maxStep),
            _ => 0f,
        };

        var newY = ClampInsideCourt(Y + delta, courtHeight);
        Velocity = deltaSeconds > 0f ? (newY - Y) / deltaSeconds : 0f;
        Y = newY;
    }

    /// <summary>Puts the paddle back at a position, stopped and with its full length.</summary>
    /// <param name="centerY">New center Y.</param>
    internal void ResetTo(float centerY)
    {
        Y = centerY;
        Velocity = 0f;
        Height = BaseHeight;
    }

    /// <summary>Restores the full length without moving the paddle.</summary>
    internal void RestoreHeight() => Height = BaseHeight;

    /// <summary>Reduces the length by a fraction of the base length, down to a minimum scale.</summary>
    /// <param name="fraction">Fraction of <see cref="BaseHeight"/> to remove.</param>
    /// <param name="minScale">Smallest allowed length, as a fraction of <see cref="BaseHeight"/>.</param>
    internal void Shrink(float fraction, float minScale) =>
        Height = MathF.Max(BaseHeight * minScale, Height - BaseHeight * fraction);

    /// <summary>Keeps the whole paddle between the top and bottom walls.</summary>
    private float ClampInsideCourt(float centerY, float courtHeight)
    {
        var halfHeight = Height / 2f;
        return Math.Clamp(centerY, halfHeight, courtHeight - halfHeight);
    }
}
