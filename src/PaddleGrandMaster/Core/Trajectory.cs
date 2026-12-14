using System;
using System.Numerics;

namespace PaddleGrandMaster.Core;

/// <summary>Predicts where a ball will be. Used by the CPU to decide where to go.</summary>
public static class Trajectory
{
    private const float SimulationStep = 1f / 120f;
    private const float MaxSimulatedSeconds = 4f;

    /// <summary>
    /// Predicts the ball's Y when it reaches <paramref name="targetX"/>, including wall
    /// bounces. Returns the current Y if the ball moves away from that X.
    /// </summary>
    /// <param name="position">Current ball center.</param>
    /// <param name="velocity">Current ball velocity.</param>
    /// <param name="radius">Ball radius.</param>
    /// <param name="targetX">X where the ball center should be when it meets the paddle.</param>
    /// <param name="courtHeight">Court height (walls at 0 and this value).</param>
    /// <param name="gravity">Vertical acceleration; zero uses an exact formula, otherwise the path is simulated.</param>
    public static float PredictY(
        Vector2 position,
        Vector2 velocity,
        float radius,
        float targetX,
        float courtHeight,
        float gravity = 0f)
    {
        if (MathF.Abs(velocity.X) < 0.0001f || (targetX - position.X) / velocity.X < 0f)
        {
            return position.Y;
        }

        return gravity == 0f
            ? PredictStraight(position, velocity, radius, targetX, courtHeight)
            : PredictWithGravity(position, velocity, radius, targetX, courtHeight, gravity);
    }

    /// <summary>Mirrors a Y coordinate back into [radius, height - radius], as wall bounces do.</summary>
    /// <param name="y">Y as if there were no walls.</param>
    /// <param name="radius">Ball radius.</param>
    /// <param name="courtHeight">Court height.</param>
    public static float FoldIntoCourt(float y, float radius, float courtHeight)
    {
        var span = courtHeight - 2f * radius;
        if (span <= 0f)
        {
            return courtHeight / 2f;
        }

        // Unfolded, the bouncing ball moves on a straight line; folding maps it back.
        var period = 2f * span;
        var shifted = (y - radius) % period;
        if (shifted < 0f)
        {
            shifted += period;
        }

        if (shifted > span)
        {
            shifted = period - shifted;
        }

        return shifted + radius;
    }

    /// <summary>Exact prediction: a straight line folded over the walls.</summary>
    private static float PredictStraight(Vector2 position, Vector2 velocity, float radius, float targetX, float courtHeight)
    {
        var time = (targetX - position.X) / velocity.X;
        return FoldIntoCourt(position.Y + velocity.Y * time, radius, courtHeight);
    }

    /// <summary>With gravity the path is a curve, so we step a copy of the ball forward in time.</summary>
    private static float PredictWithGravity(
        Vector2 position,
        Vector2 velocity,
        float radius,
        float targetX,
        float courtHeight,
        float gravity)
    {
        var movingRight = velocity.X > 0f;

        for (var elapsed = 0f; elapsed < MaxSimulatedSeconds; elapsed += SimulationStep)
        {
            velocity.Y += gravity * SimulationStep;
            position += velocity * SimulationStep;

            if (position.Y < radius)
            {
                position.Y = 2f * radius - position.Y;
                velocity.Y = MathF.Abs(velocity.Y);
            }
            else if (position.Y > courtHeight - radius)
            {
                position.Y = 2f * (courtHeight - radius) - position.Y;
                velocity.Y = -MathF.Abs(velocity.Y);
            }

            if (movingRight ? position.X >= targetX : position.X <= targetX)
            {
                break;
            }
        }

        return Math.Clamp(position.Y, radius, courtHeight - radius);
    }
}
