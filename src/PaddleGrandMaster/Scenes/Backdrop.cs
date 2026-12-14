using System;
using Microsoft.Xna.Framework;
using PaddleGrandMaster.Rendering;

namespace PaddleGrandMaster.Scenes;

/// <summary>Dim "attract mode" court with a ball bouncing behind the menus.</summary>
public sealed class Backdrop
{
    private const float BallRadius = 8f;
    private readonly int _width;
    private readonly int _height;
    private Vector2 _ball;
    private Vector2 _velocity = new(260f, 170f);

    /// <summary>Creates the backdrop for a screen size.</summary>
    /// <param name="width">Virtual screen width.</param>
    /// <param name="height">Virtual screen height.</param>
    public Backdrop(int width, int height)
    {
        _width = width;
        _height = height;
        _ball = new Vector2(width * 0.3f, height * 0.6f);
    }

    /// <summary>Moves the decorative ball.</summary>
    /// <param name="deltaSeconds">Frame duration.</param>
    public void Update(float deltaSeconds)
    {
        _ball += _velocity * deltaSeconds;

        if (_ball.X < BallRadius || _ball.X > _width - BallRadius)
        {
            _velocity.X = -_velocity.X;
            _ball.X = Math.Clamp(_ball.X, BallRadius, _width - BallRadius);
        }

        if (_ball.Y < BallRadius || _ball.Y > _height - BallRadius)
        {
            _velocity.Y = -_velocity.Y;
            _ball.Y = Math.Clamp(_ball.Y, BallRadius, _height - BallRadius);
        }
    }

    /// <summary>Draws the center line and the ball, both faded.</summary>
    /// <param name="renderer">Where to draw.</param>
    public void Draw(Renderer renderer)
    {
        CourtDrawing.DrawCenterLine(renderer, Vector2.Zero, 0.5f);
        renderer.FillCircle(_ball, BallRadius, renderer.Theme.Ball * 0.18f);
    }
}

/// <summary>Drawing helpers shared by the match and the menus.</summary>
public static class CourtDrawing
{
    /// <summary>Dashed vertical line in the middle of the screen.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="offset">Displacement (used by screen shake).</param>
    /// <param name="opacity">0 to 1.</param>
    public static void DrawCenterLine(Renderer renderer, Vector2 offset, float opacity = 1f)
    {
        var x = renderer.Width / 2f - 2f + offset.X;
        for (var y = 12f; y < renderer.Height; y += 36f)
        {
            renderer.FillRect(x, y + offset.Y, 4f, 20f, renderer.Theme.CourtLine * opacity);
        }
    }

    /// <summary>Top and bottom walls.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="offset">Displacement (used by screen shake).</param>
    public static void DrawBounds(Renderer renderer, Vector2 offset)
    {
        renderer.FillRect(offset.X, offset.Y, renderer.Width, 4f, renderer.Theme.CourtLine);
        renderer.FillRect(offset.X, renderer.Height - 4f + offset.Y, renderer.Width, 4f, renderer.Theme.CourtLine);
    }

    /// <summary>Darkens everything drawn so far, for overlays and pause screens.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="amount">0 (no change) to 1 (black).</param>
    public static void Dim(Renderer renderer, float amount = 0.65f) =>
        renderer.FillRect(0f, 0f, renderer.Width, renderer.Height, Color.Black * amount);

    /// <summary>Screen title in the standard position.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="title">Text of the title.</param>
    /// <param name="y">Top of the title.</param>
    public static void DrawTitle(Renderer renderer, string title, float y = 60f) =>
        renderer.DrawText(renderer.TitleFont, title, new Vector2(renderer.Width / 2f, y), renderer.Theme.Text, TextAlign.Center, 0.8f);

    /// <summary>Small dim text centered near the bottom of the screen (hints, help).</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="text">Text to draw.</param>
    /// <param name="y">Top of the text.</param>
    public static void DrawFooter(Renderer renderer, string text, float y = 665f) =>
        renderer.DrawText(renderer.UiFont, text, new Vector2(renderer.Width / 2f, y), renderer.Theme.TextDim, TextAlign.Center, 0.7f);
}
