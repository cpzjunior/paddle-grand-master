namespace PaddleGrandMaster.Core;

/// <summary>How the <see cref="PaddleCommand.Value"/> of a command must be interpreted.</summary>
public enum PaddleCommandMode
{
    /// <summary>Do not move.</summary>
    Idle,

    /// <summary>Value is a direction from -1 (up) to 1 (down). Used by keyboard and gamepad.</summary>
    Velocity,

    /// <summary>Value is a target Y position. Used by mouse and CPU.</summary>
    Target,
}

/// <summary>
/// What a controller wants its paddle to do this frame. The paddle decides how far it can
/// actually move, so every input device obeys the same speed limit.
/// </summary>
/// <param name="Mode">How to read <paramref name="Value"/>.</param>
/// <param name="Value">A direction or a target Y, depending on <paramref name="Mode"/>.</param>
/// <param name="SpeedScale">Fraction of the paddle's max speed to use (CPUs move slower than the limit).</param>
public readonly record struct PaddleCommand(PaddleCommandMode Mode, float Value, float SpeedScale = 1f)
{
    /// <summary>
    /// True on the frame the controller asks to arm the boost. Ignored unless the meter is full.
    /// </summary>
    public bool UseBoost { get; init; }

    /// <summary>A command that keeps the paddle still.</summary>
    public static PaddleCommand Idle => new(PaddleCommandMode.Idle, 0f);

    /// <summary>Moves in a direction at full speed.</summary>
    /// <param name="direction">-1 (up) to 1 (down).</param>
    public static PaddleCommand Move(float direction) => new(PaddleCommandMode.Velocity, direction);

    /// <summary>Moves toward a Y position without overshooting it.</summary>
    /// <param name="targetY">Where the paddle center should go.</param>
    /// <param name="speedScale">Fraction of the max speed to use.</param>
    public static PaddleCommand MoveTo(float targetY, float speedScale = 1f) =>
        new(PaddleCommandMode.Target, targetY, speedScale);
}
