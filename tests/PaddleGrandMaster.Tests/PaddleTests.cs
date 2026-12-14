using System;
using System.Collections.Generic;
using System.Linq;
using PaddleGrandMaster.Core;
using Xunit;

namespace PaddleGrandMaster.Tests;

public class PaddleTests
{
    private const float Dt = 1f / 60f;
    private const float CourtHeight = 720f;

    private static Paddle NewPaddle(float y = 360f) => new(Side.Left, 50f, y, 18f, 110f, 600f);

    [Fact]
    public void Velocity_command_moves_at_max_speed()
    {
        var paddle = NewPaddle();

        paddle.Apply(PaddleCommand.Move(1f), Dt, CourtHeight);

        Assert.Equal(360f + 600f * Dt, paddle.Y, 3);
        Assert.Equal(600f, paddle.Velocity, 1);
    }

    [Fact]
    public void Paddle_never_leaves_the_court()
    {
        var paddle = NewPaddle();

        for (var i = 0; i < 300; i++)
        {
            paddle.Apply(PaddleCommand.Move(-1f), Dt, CourtHeight);
        }

        Assert.Equal(0f, paddle.Top, 3);
    }

    [Fact]
    public void Target_command_is_speed_limited_and_never_overshoots()
    {
        var paddle = NewPaddle();

        paddle.Apply(PaddleCommand.MoveTo(700f), Dt, CourtHeight);
        Assert.Equal(360f + 600f * Dt, paddle.Y, 3);

        for (var i = 0; i < 120; i++)
        {
            paddle.Apply(PaddleCommand.MoveTo(400f), Dt, CourtHeight);
        }

        Assert.Equal(400f, paddle.Y, 3);
    }

    [Fact]
    public void Speed_scale_slows_the_paddle()
    {
        var paddle = NewPaddle();

        paddle.Apply(PaddleCommand.MoveTo(700f, speedScale: 0.5f), Dt, CourtHeight);

        Assert.Equal(360f + 300f * Dt, paddle.Y, 3);
    }
}
