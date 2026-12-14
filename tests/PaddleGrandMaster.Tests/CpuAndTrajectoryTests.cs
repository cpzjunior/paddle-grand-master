using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using PaddleGrandMaster.Core;
using PaddleGrandMaster.Core.Controllers;
using PaddleGrandMaster.Core.Events;
using Xunit;

namespace PaddleGrandMaster.Tests;

public class TrajectoryTests
{
    [Theory]
    [InlineData(300f, 300f)]
    [InlineData(-50f, 70f)] // above the top: mirrored down (radius 10)
    [InlineData(760f, 660f)] // below the bottom: mirrored up
    public void Fold_mirrors_positions_back_into_the_court(float y, float expected)
    {
        Assert.Equal(expected, Trajectory.FoldIntoCourt(y, radius: 10f, courtHeight: 720f), 3);
    }

    [Fact]
    public void Predicts_straight_path()
    {
        var y = Trajectory.PredictY(new Vector2(100f, 300f), new Vector2(100f, 50f), 10f, 300f, 720f);

        Assert.Equal(400f, y, 3);
    }

    [Fact]
    public void Predicts_path_with_one_wall_bounce()
    {
        // Rises 400 units from y=100: hits the top (y=10) after 90, then comes back down 310 -> y=320.
        var y = Trajectory.PredictY(new Vector2(0f, 100f), new Vector2(400f, -400f), 10f, 400f, 720f);

        Assert.Equal(320f, y, 3);
    }

    [Fact]
    public void Ball_moving_away_keeps_current_height()
    {
        var y = Trajectory.PredictY(new Vector2(500f, 200f), new Vector2(-300f, 100f), 10f, 1200f, 720f);

        Assert.Equal(200f, y);
    }
}

public class CpuControllerTests
{
    private const float Dt = 1f / 60f;

    private static Match ServedMatch(Side server)
    {
        var match = new Match(MatchRules.Default, Court.Default, new EventBus(), new Random(5), server);
        while (match.Phase != MatchPhase.InPlay)
        {
            match.Update(Dt, PaddleCommand.Idle, PaddleCommand.Idle);
        }

        return match;
    }

    [Fact]
    public void Cpu_returns_to_center_when_the_ball_moves_away()
    {
        var match = ServedMatch(Side.Right); // ball travels left, away from the right paddle
        var cpu = new CpuController(CpuProfile.Master, new Random(1));

        var command = cpu.GetCommand(match, Side.Right, Dt);

        Assert.Equal(PaddleCommandMode.Target, command.Mode);
        Assert.Equal(match.Court.CenterY, command.Value);
    }

    [Fact]
    public void Cpu_aims_near_the_predicted_intercept_after_reacting()
    {
        var match = ServedMatch(Side.Left); // ball travels right, toward the CPU
        var profile = CpuProfile.Master;
        var cpu = new CpuController(profile, new Random(1));
        var paddle = match.GetPaddle(Side.Right);

        PaddleCommand command = default;
        for (var t = 0f; t <= profile.ReactionTime + Dt; t += Dt)
        {
            command = cpu.GetCommand(match, Side.Right, Dt);
        }

        var predicted = Trajectory.PredictY(
            match.Balls[0].Position, match.Balls[0].Velocity, match.Balls[0].Radius, paddle.FaceX - match.Balls[0].Radius, match.Court.Height);
        Assert.InRange(command.Value, predicted - profile.AimError, predicted + profile.AimError);
        Assert.Equal(profile.SpeedScale, command.SpeedScale);
    }
}
