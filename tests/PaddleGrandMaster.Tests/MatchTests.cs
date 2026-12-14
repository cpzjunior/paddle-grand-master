using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using PaddleGrandMaster.Core;
using PaddleGrandMaster.Core.Controllers;
using PaddleGrandMaster.Core.Events;
using Xunit;

namespace PaddleGrandMaster.Tests;

public class MatchTests
{
    private const float Dt = 1f / 60f;

    private readonly EventBus _bus = new();
    private readonly List<object> _events = new();

    public MatchTests()
    {
        _bus.Subscribe<BallServed>(_events.Add);
        _bus.Subscribe<BallHitPaddle>(_events.Add);
        _bus.Subscribe<BallHitWall>(_events.Add);
        _bus.Subscribe<PointScored>(_events.Add);
        _bus.Subscribe<SetWon>(_events.Add);
        _bus.Subscribe<MatchWon>(_events.Add);
    }

    private Match NewMatch(Side firstServer = Side.Left, int seed = 7) =>
        new(MatchRules.Default, Court.Default, _bus, new Random(seed), firstServer);

    private static void Step(Match match, int frames = 1)
    {
        for (var i = 0; i < frames; i++)
        {
            match.Update(Dt, PaddleCommand.Idle, PaddleCommand.Idle);
        }
    }

    private static void StepUntil(Match match, Func<bool> condition, int maxFrames = 10_000)
    {
        for (var i = 0; i < maxFrames && !condition(); i++)
        {
            Step(match);
        }

        Assert.True(condition(), "Condition not reached in time.");
    }

    [Fact]
    public void Match_starts_serving_with_ball_centered()
    {
        var match = NewMatch();

        Assert.Equal(MatchPhase.Serving, match.Phase);
        Assert.Equal(new Vector2(640f, 360f), match.Balls[0].Position);
        Assert.Equal(Vector2.Zero, match.Balls[0].Velocity);
    }

    [Theory]
    [InlineData(Side.Left, 1f)]
    [InlineData(Side.Right, -1f)]
    public void Serve_launches_toward_the_receiver_after_the_delay(Side server, float expectedDirection)
    {
        var match = NewMatch(server);

        StepUntil(match, () => match.Phase == MatchPhase.InPlay);

        Assert.Equal(expectedDirection, MathF.Sign(match.Balls[0].Velocity.X));
        Assert.Equal(MatchRules.Default.BallServeSpeed, match.Balls[0].Speed, 1);
        Assert.Contains(_events, e => e is BallServed served && served.Server == server);
    }

    [Fact]
    public void Ball_bounces_off_the_top_wall()
    {
        var match = NewMatch();
        StepUntil(match, () => match.Phase == MatchPhase.InPlay);
        match.Balls[0].Position = new Vector2(640f, 12f);
        match.Balls[0].Velocity = new Vector2(100f, -600f);

        Step(match);

        Assert.True(match.Balls[0].Velocity.Y > 0f);
        Assert.True(match.Balls[0].Position.Y >= match.Balls[0].Radius);
        Assert.Contains(_events, e => e is BallHitWall);
    }

    [Fact]
    public void Paddle_returns_the_ball_and_speeds_it_up()
    {
        var match = NewMatch();
        StepUntil(match, () => match.Phase == MatchPhase.InPlay);
        var left = match.GetPaddle(Side.Left);
        match.Balls[0].Position = new Vector2(left.FaceX + 20f, left.Y);
        match.Balls[0].Velocity = new Vector2(-500f, 0f);

        Step(match, 3);

        Assert.True(match.Balls[0].Velocity.X > 0f);
        Assert.Equal(500f + MatchRules.Default.BallSpeedIncreasePerHit, match.Balls[0].Speed, 1);
        Assert.Contains(_events, e => e is BallHitPaddle hit && hit.Side == Side.Left);
    }

    [Fact]
    public void Very_fast_ball_does_not_tunnel_through_the_paddle()
    {
        var match = NewMatch();
        StepUntil(match, () => match.Phase == MatchPhase.InPlay);
        var right = match.GetPaddle(Side.Right);
        match.Balls[0].Position = new Vector2(right.FaceX - 15f, right.Y);
        match.Balls[0].Velocity = new Vector2(MatchRules.Default.BallMaxSpeed * 3f, 0f);

        Step(match);

        Assert.True(match.Balls[0].Velocity.X < 0f);
        Assert.True(match.Balls[0].Position.X < right.FaceX);
    }

    [Fact]
    public void Hitting_the_paddle_edge_produces_a_steeper_angle_than_the_center()
    {
        float AngleAfterHit(float offsetFromCenter)
        {
            var match = NewMatch();
            StepUntil(match, () => match.Phase == MatchPhase.InPlay);
            var left = match.GetPaddle(Side.Left);
            match.Balls[0].Position = new Vector2(left.FaceX + 20f, left.Y + offsetFromCenter);
            match.Balls[0].Velocity = new Vector2(-500f, 0f);
            Step(match, 3);
            return MathF.Abs(MathF.Atan2(match.Balls[0].Velocity.Y, match.Balls[0].Velocity.X));
        }

        Assert.True(AngleAfterHit(50f) > AngleAfterHit(0f) + 0.5f);
    }

    [Fact]
    public void Missed_ball_scores_for_the_opponent_and_switches_server()
    {
        var match = NewMatch(Side.Left);
        StepUntil(match, () => match.Phase == MatchPhase.InPlay);
        match.Balls[0].Position = new Vector2(5f, 100f);
        match.Balls[0].Velocity = new Vector2(-800f, 0f);

        Step(match, 3);

        Assert.Equal(1, match.Score.Points(Side.Right));
        Assert.Equal(MatchPhase.PointScored, match.Phase);
        Assert.Equal(Side.Right, match.Server);
        Assert.Contains(_events, e => e is PointScored scored && scored.Scorer == Side.Right);

        StepUntil(match, () => match.Phase == MatchPhase.Serving);
    }

    [Fact]
    public void Full_match_against_the_cpu_finishes_with_consistent_events()
    {
        var match = NewMatch(seed: 3);
        var cpu = new CpuController(CpuProfile.Challenger, new Random(11));

        for (var frame = 0; frame < 60 * 60 * 30 && match.Phase != MatchPhase.Finished; frame++)
        {
            if (match.Phase == MatchPhase.SetOver)
            {
                match.ContinueToNextSet();
            }

            // Left side stands still in the middle; the CPU should win comfortably.
            var right = cpu.GetCommand(match, Side.Right, Dt);
            match.Update(Dt, PaddleCommand.Idle, right);
        }

        Assert.Equal(MatchPhase.Finished, match.Phase);
        Assert.Equal(Side.Right, match.Score.Winner);
        Assert.Single(_events.OfType<MatchWon>());
        Assert.Equal(match.Score.CompletedSets.Count, _events.OfType<SetWon>().Count() + 1);
    }

    [Theory]
    [InlineData(Side.Left)]
    [InlineData(Side.Right)]
    public void Force_win_ends_the_match_through_the_normal_events(Side winner)
    {
        var match = NewMatch();

        match.ForceWin(winner);

        Assert.Equal(MatchPhase.Finished, match.Phase);
        Assert.Equal(winner, match.Score.Winner);
        Assert.Equal(MatchRules.Default.SetsToWin, match.Score.CompletedSets.Count);
        Assert.Single(_events.OfType<MatchWon>());
    }

    [Fact]
    public void Same_seed_produces_the_same_serve()
    {
        var first = NewMatch(seed: 42);
        var second = NewMatch(seed: 42);

        StepUntil(first, () => first.Phase == MatchPhase.InPlay);
        StepUntil(second, () => second.Phase == MatchPhase.InPlay);

        Assert.Equal(first.Balls[0].Velocity, second.Balls[0].Velocity);
    }
}
