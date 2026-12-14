namespace PaddleGrandMaster.Core;

/// <summary>
/// Size of the playing field in "court units". The renderer draws one court unit as one
/// pixel of the 1280x720 virtual screen, but the rules never need to know that.
/// </summary>
/// <param name="Width">Horizontal size; goals are behind x = 0 and x = Width.</param>
/// <param name="Height">Vertical size; the ball bounces at y = 0 and y = Height.</param>
public sealed record Court(float Width, float Height)
{
    /// <summary>The standard 1280x720 court.</summary>
    public static Court Default { get; } = new(1280f, 720f);

    /// <summary>X coordinate of the center line.</summary>
    public float CenterX => Width / 2f;

    /// <summary>Y coordinate of the middle of the court.</summary>
    public float CenterY => Height / 2f;
}
