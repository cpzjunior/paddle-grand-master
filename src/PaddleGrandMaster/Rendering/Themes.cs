using System;
using Microsoft.Xna.Framework;
using PaddleGrandMaster.Settings;

namespace PaddleGrandMaster.Rendering;

/// <summary>
/// Every color the game uses. Scenes ask the <see cref="Renderer"/> for its current theme
/// instead of hard-coding colors, so switching themes is instant.
/// </summary>
/// <param name="Background">Screen background.</param>
/// <param name="Panel">Boxes drawn over the court (set summary, bracket slots).</param>
/// <param name="CourtLine">Center line, walls and other quiet decorations.</param>
/// <param name="Text">Main text.</param>
/// <param name="TextDim">Secondary text (hints, losers in the bracket).</param>
/// <param name="Accent">Highlights: selected menu row, warnings, titles.</param>
/// <param name="Opponent">The CPU paddle and its texts.</param>
/// <param name="Ball">The ball.</param>
public sealed record Theme(
    Color Background,
    Color Panel,
    Color CourtLine,
    Color Text,
    Color TextDim,
    Color Accent,
    Color Opponent,
    Color Ball);

/// <summary>The available themes, indexed by <see cref="ThemeId"/>.</summary>
public static class ThemeCatalog
{
    /// <summary>Returns the colors of a theme.</summary>
    /// <param name="id">Which theme.</param>
    public static Theme Get(ThemeId id) => id switch
    {
        ThemeId.RetroGreen => new Theme(
            new Color(6, 18, 10), new Color(14, 34, 20), new Color(28, 66, 38), new Color(170, 255, 170),
            new Color(90, 150, 100), new Color(220, 255, 120), new Color(255, 150, 90), new Color(200, 255, 200)),
        ThemeId.Sunset => new Theme(
            new Color(38, 16, 46), new Color(56, 26, 66), new Color(92, 52, 102), new Color(255, 232, 220),
            new Color(190, 150, 170), new Color(255, 176, 84), new Color(255, 92, 122), new Color(255, 240, 230)),
        ThemeId.Paper => new Theme(
            new Color(238, 233, 220), new Color(250, 247, 238), new Color(196, 186, 166), new Color(40, 40, 48),
            new Color(118, 110, 100), new Color(214, 90, 36), new Color(196, 44, 72), new Color(40, 40, 48)),
        _ => new Theme(
            new Color(11, 15, 26), new Color(20, 27, 45), new Color(42, 54, 80), new Color(230, 236, 245),
            new Color(128, 142, 170), new Color(255, 206, 84), new Color(255, 107, 129), Color.White),
    };
}

/// <summary>Colors of the player's paddle, indexed by <see cref="PaddleColor"/>.</summary>
public static class PaddleColors
{
    /// <summary>Returns the color of an option.</summary>
    /// <param name="color">Which option.</param>
    public static Color Get(PaddleColor color) => color switch
    {
        PaddleColor.Cyan => new Color(72, 200, 240),
        PaddleColor.Lime => new Color(110, 210, 90),
        PaddleColor.Gold => new Color(240, 190, 60),
        PaddleColor.Violet => new Color(160, 120, 255),
        PaddleColor.Orange => new Color(255, 140, 50),
        PaddleColor.Pink => new Color(255, 110, 200),
        _ => throw new ArgumentOutOfRangeException(nameof(color), color, "Unknown paddle color."),
    };
}
