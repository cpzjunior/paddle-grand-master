using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using PaddleGrandMaster.Core;
using PaddleGrandMaster.Core.Controllers;
using PaddleGrandMaster.Core.Events;
using Xunit;

namespace PaddleGrandMaster.Tests;

public class BoostTests
{
    private const float Dt = 1f / 60f;

    private readonly EventBus _bus = new();
    private readonly List<object> _events = new();

    public BoostTests()
    {
        _bus.Subscribe<BallHitPaddle>(_events.Add);
        _bus.Subscribe<BoostReady>(_events.Add);
        _bus.Subscribe<BoostArmed>(_events.Add);
    }

    private Match InPlay(MatchRules? rules = null)
    {
        var match = new Match(rules ?? MatchRules.Default, Court.Default, _bus, new Random(3));
        while (match.Phase != MatchPhase.InPlay)
        {
            match.Update(Dt, PaddleCommand.Idle, PaddleCommand.Idle);
        }

        return match;
    }

    /// <summary>Puts the ball just in front of the left paddle and lets the paddle return it.</summary>
    private static void ReturnWithLeftPaddle(Match match, float offsetFromCenter = 0f, float speed = 500f, PaddleCommand? left = null)
    {
        var paddle = match.GetPaddle(Side.Left);
        var ball = match.Balls[0];
        ball.Position = new Vector2(paddle.FaceX + 20f, paddle.Y + offsetFromCenter);
        ball.Velocity = new Vector2(-speed, 0f);
        match.Update(Dt, left ?? PaddleCommand.Idle, PaddleCommand.Idle);
        match.Update(Dt, PaddleCommand.Idle, PaddleCommand.Idle);
    }

    [Fact]
    public void Returns_charge_the_meter_and_edge_hits_charge_more()
    {
        var center = InPlay();
        ReturnWithLeftPaddle(center);

        var edge = InPlay();
        ReturnWithLeftPaddle(edge, offsetFromCenter: 50f);

        Assert.Equal(MatchRules.Default.BoostPerHit, center.BoostMeter(Side.Left), 3);
        Assert.True(edge.BoostMeter(Side.Left) > center.BoostMeter(Side.Left));
    }

    [Fact]
    public void Boost_cannot_be_armed_before_the_meter_is_full()
    {
        var match = InPlay();

        match.Update(Dt, PaddleCommand.Idle with { UseBoost = true }, PaddleCommand.Idle);

        Assert.False(match.IsBoostArmed(Side.Left));
    }

    [Fact]
    public void Full_meter_arms_a_faster_return_that_lasts_one_crossing()
    {
        var match = InPlay();
        for (var i = 0; i < 5; i++)
        {
            ReturnWithLeftPaddle(match);
        }

        Assert.Contains(_events, e => e is BoostReady ready && ready.Side == Side.Left);

        match.Update(Dt, PaddleCommand.Idle with { UseBoost = true }, PaddleCommand.Idle);
        Assert.True(match.IsBoostArmed(Side.Left));
        Assert.Equal(0f, match.BoostMeter(Side.Left));

        ReturnWithLeftPaddle(match, speed: 500f);
        var normal = 500f + MatchRules.Default.BallSpeedIncreasePerHit;
        Assert.Equal(normal * MatchRules.Default.BoostSpeedMultiplier, match.Balls[0].Speed, 1);
        Assert.True(match.Balls[0].IsBoosted);
        Assert.False(match.IsBoostArmed(Side.Left));

        // The right paddle returns it: back to normal speed plus the usual increase.
        var right = match.GetPaddle(Side.Right);
        match.Balls[0].Position = new Vector2(right.FaceX - 20f, right.Y);
        match.Update(Dt, PaddleCommand.Idle, PaddleCommand.Idle);
        match.Update(Dt, PaddleCommand.Idle, PaddleCommand.Idle);

        Assert.False(match.Balls[0].IsBoosted);
        Assert.Equal(normal + MatchRules.Default.BallSpeedIncreasePerHit, match.Balls[0].Speed, 1);
    }

    [Fact]
    public void Disabled_boost_never_charges()
    {
        var match = InPlay(MatchRules.Default with { BoostEnabled = false });

        ReturnWithLeftPaddle(match);

        Assert.Equal(0f, match.BoostMeter(Side.Left));
    }

    [Fact]
    public void Cpu_arms_its_boost_when_full_and_a_ball_is_coming()
    {
        var match = new Match(MatchRules.Default, Court.Default, _bus, new Random(3), firstServer: Side.Left);
        var cpu = new CpuController(CpuProfile.Master, new Random(1));
        var rookie = new CpuController(CpuProfile.Rookie, new Random(1));

        // Fill the right meter with direct returns.
        while (match.Phase != MatchPhase.InPlay)
        {
            match.Update(Dt, PaddleCommand.Idle, PaddleCommand.Idle);
        }

        var right = match.GetPaddle(Side.Right);
        for (var i = 0; i < 5; i++)
        {
            match.Balls[0].Position = new Vector2(right.FaceX - 20f, right.Y);
            match.Balls[0].Velocity = new Vector2(500f, 0f);
            match.Update(Dt, PaddleCommand.Idle, PaddleCommand.Idle);
            match.Update(Dt, PaddleCommand.Idle, PaddleCommand.Idle);
        }

        match.Balls[0].Position = new Vector2(640f, 360f);
        match.Balls[0].Velocity = new Vector2(500f, 0f);

        Assert.False(rookie.GetCommand(match, Side.Right, Dt).UseBoost);
        Assert.True(cpu.GetCommand(match, Side.Right, Dt).UseBoost);
    }
}
