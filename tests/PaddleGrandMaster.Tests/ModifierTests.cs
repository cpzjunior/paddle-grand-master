using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using PaddleGrandMaster.Core;
using PaddleGrandMaster.Core.Controllers;
using PaddleGrandMaster.Core.Events;
using PaddleGrandMaster.Settings;
using Xunit;

namespace PaddleGrandMaster.Tests;

public class ModifierTests
{
    private const float Dt = 1f / 60f;

    private static Match InPlay(MatchRules rules)
    {
        var match = new Match(rules, Court.Default, new EventBus(), new Random(3));
        while (match.Phase != MatchPhase.InPlay)
        {
            match.Update(Dt, PaddleCommand.Idle, PaddleCommand.Idle);
        }

        return match;
    }

    [Fact]
    public void Multi_ball_serves_one_ball_to_each_side()
    {
        var match = InPlay(ArenaModifiers.Apply(MatchRules.Default, ArenaModifier.MultiBall));

        Assert.Equal(2, match.Balls.Count);
        Assert.True(match.Balls[0].Velocity.X * match.Balls[1].Velocity.X < 0f);
    }

    [Fact]
    public void Gravity_pulls_the_ball_down()
    {
        var match = InPlay(ArenaModifiers.Apply(MatchRules.Default, ArenaModifier.Gravity));
        var before = match.Balls[0].Velocity.Y;

        match.Update(Dt, PaddleCommand.Idle, PaddleCommand.Idle);

        Assert.True(match.Balls[0].Velocity.Y > before);
    }

    [Fact]
    public void Shrinking_paddles_get_shorter_on_hit_and_recover_after_the_point()
    {
        var match = InPlay(ArenaModifiers.Apply(MatchRules.Default, ArenaModifier.ShrinkingPaddles));
        var left = match.GetPaddle(Side.Left);
        match.Balls[0].Position = new Vector2(left.FaceX + 20f, left.Y);
        match.Balls[0].Velocity = new Vector2(-500f, 0f);

        match.Update(Dt, PaddleCommand.Idle, PaddleCommand.Idle);
        match.Update(Dt, PaddleCommand.Idle, PaddleCommand.Idle);
        Assert.True(left.Height < left.BaseHeight);

        match.Balls[0].Position = new Vector2(1275f, 100f);
        match.Balls[0].Velocity = new Vector2(800f, 0f);
        for (var i = 0; i < 200 && match.Phase != MatchPhase.Serving; i++)
        {
            match.Update(Dt, PaddleCommand.Idle, PaddleCommand.Idle);
        }

        Assert.Equal(left.BaseHeight, left.Height);
    }

    [Fact]
    public void Gravity_prediction_differs_from_straight_line()
    {
        var position = new Vector2(100f, 200f);
        var velocity = new Vector2(400f, 0f);

        var straight = Trajectory.PredictY(position, velocity, 9f, 900f, 720f);
        var curved = Trajectory.PredictY(position, velocity, 9f, 900f, 720f, gravity: 300f);

        Assert.Equal(200f, straight, 3);
        Assert.True(curved > straight + 100f);
    }

    [Fact]
    public void Cpu_ratings_follow_difficulty()
    {
        Assert.True(CpuProfile.Master.Rating > CpuProfile.Challenger.Rating);
        Assert.True(CpuProfile.Challenger.Rating > CpuProfile.Rookie.Rating);
    }

    [Fact]
    public void Quick_match_settings_map_to_rules()
    {
        var settings = new QuickMatchSettings
        {
            PointsPerSet = 7,
            SetsToWin = 3,
            WinByTwo = true,
            PaddleSize = PaddleSize.Large,
            PaddleDistance = PaddleDistance.VeryNear,
            Acceleration = BallAcceleration.None,
            Modifier = ArenaModifier.MultiBall,
        };

        var rules = settings.ToRules();

        Assert.Equal(7, rules.PointsPerSet);
        Assert.Equal(3, rules.SetsToWin);
        Assert.True(rules.WinByTwo);
        Assert.True(rules.PaddleHeight > MatchRules.Default.PaddleHeight);
        Assert.True(rules.PaddleInset > MatchRules.Default.PaddleInset);
        Assert.Equal(0f, rules.BallSpeedIncreasePerHit);
        Assert.Equal(2, rules.BallCount);
    }

    [Fact]
    public void Cpu_survives_a_double_ball_match()
    {
        var match = new Match(ArenaModifiers.Apply(MatchRules.Default, ArenaModifier.MultiBall), Court.Default, new EventBus(), new Random(1));
        var cpu = new CpuController(CpuProfile.Master, new Random(2));

        for (var frame = 0; frame < 60 * 60 * 10 && match.Phase != MatchPhase.Finished; frame++)
        {
            if (match.Phase == MatchPhase.SetOver)
            {
                match.ContinueToNextSet();
            }

            match.Update(Dt, PaddleCommand.Idle, cpu.GetCommand(match, Side.Right, Dt));
        }

        Assert.Equal(Side.Right, match.Score.Winner);
    }
}
