using System;
using PaddleGrandMaster.Core;
using PaddleGrandMaster.Input;
using PaddleGrandMaster.Rendering;
using Microsoft.Xna.Framework;
using Xunit;

namespace PaddleGrandMaster.Tests;

public class TouchPaddleTests
{
    private readonly TouchPaddle _paddle = new();

    [Theory]
    [InlineData(100f, 500f)]
    [InlineData(-80f, 30f)]
    [InlineData(630f, 700f)]
    public void The_paddle_goes_to_the_finger_on_the_left_half(float x, float y)
    {
        Assert.Equal(PaddleCommand.MoveTo(300f), _paddle.Read(new[] { new TouchPoint(1, true, new Vector2(100f, 300f)) }));
        Assert.Equal(PaddleCommand.MoveTo(y), _paddle.Read(new[] { new TouchPoint(1, false, new Vector2(x, y)) }));
        Assert.Equal(PaddleCommand.Idle, _paddle.Read(Array.Empty<TouchPoint>()));
    }

    [Fact]
    public void The_other_thumb_arms_the_boost_once_and_never_moves_the_paddle()
    {
        var drag = new TouchPoint(1, false, new Vector2(200f, 400f));
        _paddle.Read(new[] { drag with { Started = true } });

        var tap = _paddle.Read(new[] { drag, new TouchPoint(2, true, new Vector2(900f, 100f)) });
        var held = _paddle.Read(new[] { drag, new TouchPoint(2, false, new Vector2(300f, 100f)) });

        Assert.Equal(PaddleCommand.MoveTo(400f) with { UseBoost = true }, tap);
        Assert.Equal(PaddleCommand.MoveTo(400f), held);
    }

    [Fact]
    public void A_thumb_that_lands_again_takes_over_and_the_pause_button_does_nothing_else()
    {
        _paddle.Read(new[] { new TouchPoint(1, true, new Vector2(200f, 400f)) });
        var both = _paddle.Read(new[] { new TouchPoint(1, false, new Vector2(200f, 400f)), new TouchPoint(2, true, new Vector2(100f, 90f)) });

        Assert.Equal(PaddleCommand.MoveTo(90f), both);
        Assert.Equal(PaddleCommand.Idle, new TouchPaddle().Read(new[] { new TouchPoint(3, true, TouchLayout.Pause) }));
    }
}

public class TouchMenuButtonTests
{
    /// <summary>The widest menus go from here to 1280 minus here.</summary>
    private const float RowsStart = 210f;

    [Theory]
    [InlineData(0f, -60f, MenuButton.Up)]
    [InlineData(20f, 60f, MenuButton.Down)]
    [InlineData(-90f, 10f, MenuButton.Left)]
    [InlineData(40f, -30f, MenuButton.Right)]
    public void The_side_of_the_pad_gives_the_direction(float x, float y, MenuButton expected) =>
        Assert.Equal(expected, TouchLayout.MenuButtonAt(TouchLayout.MenuPad + new Vector2(x, y)));

    [Fact]
    public void The_middle_of_the_pad_and_the_rows_are_not_buttons()
    {
        Assert.Null(TouchLayout.MenuButtonAt(TouchLayout.MenuPad));
        for (var y = 0f; y < 720f; y += 4f)
        {
            Assert.Null(TouchLayout.MenuButtonAt(new Vector2(RowsStart, y)));
            Assert.Null(TouchLayout.MenuButtonAt(new Vector2(1280f - RowsStart, y)));
        }
    }

    [Fact]
    public void A_button_counts_once_per_press()
    {
        Assert.Equal(MenuButton.Confirm, TouchLayout.PressedMenuButton(new[] { new TouchPoint(1, true, TouchLayout.MenuConfirm) }));
        Assert.Equal(MenuButton.Back, TouchLayout.PressedMenuButton(new[] { new TouchPoint(1, true, TouchLayout.MenuBack) }));
        Assert.Null(TouchLayout.PressedMenuButton(new[] { new TouchPoint(1, false, TouchLayout.MenuConfirm) }));
    }

    [Fact]
    public void Lowered_buttons_are_pressed_where_they_are_drawn()
    {
        var lowered = new[] { new TouchPoint(1, true, TouchLayout.MenuPad + new Vector2(0f, 60f + TouchLayout.LowMenuShift)) };

        Assert.Equal(MenuButton.Down, TouchLayout.PressedMenuButton(lowered, TouchLayout.LowMenuShift));
        Assert.True(TouchLayout.MenuPad.Y + TouchLayout.LowMenuShift + TouchLayout.MenuPadRadius <= 720f);
        Assert.True(TouchLayout.MenuConfirm.Y + TouchLayout.LowMenuShift + TouchLayout.MenuConfirmRadius <= 720f);
    }
}
