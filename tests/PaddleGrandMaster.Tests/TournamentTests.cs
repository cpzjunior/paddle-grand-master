using System;
using System.Collections.Generic;
using System.Linq;
using PaddleGrandMaster.Core;
using PaddleGrandMaster.Core.Tournament;
using Xunit;

namespace PaddleGrandMaster.Tests;

public class TournamentTests
{
    private static readonly PlayerProfile Player = new("Ana", "BR");

    private static Bracket NewBracket(TournamentStage stage = TournamentStage.Regional, int seed = 123) =>
        new(StageCatalog.Get(stage), Player, seed);

    [Fact]
    public void First_round_has_four_matches_and_the_player_faces_the_weakest_rival()
    {
        var bracket = NewBracket();

        Assert.Equal(4, bracket.Rounds[0].Count);
        var playerMatch = bracket.PlayerMatch!;
        Assert.Same(bracket.Rounds[0][0], playerMatch);

        var weakest = bracket.Rounds[0].SelectMany(m => new[] { m.First, m.Second })
            .Where(e => !e.IsPlayer)
            .Min(e => e.Rating);
        Assert.Equal(weakest, playerMatch.Opponent.Rating);
    }

    [Fact]
    public void Winning_three_matches_makes_the_player_champion()
    {
        var bracket = NewBracket();

        bracket.RecordPlayerResult(true);
        Assert.Equal(RoundKind.Semifinal, bracket.KindOf(bracket.CurrentRound));
        bracket.RecordPlayerResult(true);
        Assert.Equal(RoundKind.Final, bracket.KindOf(bracket.CurrentRound));
        bracket.RecordPlayerResult(true);

        Assert.Equal(BracketStatus.Champion, bracket.Status);
        Assert.Null(bracket.PlayerMatch);
        Assert.All(bracket.Rounds.SelectMany(r => r), match => Assert.NotNull(match.Winner));
    }

    [Fact]
    public void Losing_eliminates_the_player()
    {
        var bracket = NewBracket();

        bracket.RecordPlayerResult(false);

        Assert.Equal(BracketStatus.Eliminated, bracket.Status);
        Assert.Throws<InvalidOperationException>(() => bracket.RecordPlayerResult(true));
    }

    [Fact]
    public void Restoring_from_seed_rebuilds_the_same_bracket()
    {
        var original = NewBracket(seed: 77);
        original.RecordPlayerResult(true);

        var restored = Bracket.Restore(StageCatalog.Get(TournamentStage.Regional), Player, 77, roundsWon: 1);

        Assert.Equal(original.PlayerMatch!.Opponent, restored.PlayerMatch!.Opponent);
        Assert.Equal(
            original.Rounds[1].Select(m => m.First.Name + m.Second.Name),
            restored.Rounds[1].Select(m => m.First.Name + m.Second.Name));
    }

    [Theory]
    [InlineData(TournamentStage.Regional)]
    [InlineData(TournamentStage.National)]
    public void Home_stages_use_rivals_from_the_player_country(TournamentStage stage)
    {
        var rivals = StageCatalog.CreateRivals(stage, "BR", new Random(5));

        Assert.Equal(7, rivals.Count);
        Assert.All(rivals, rival => Assert.Equal("BR", rival.Origin));
        Assert.Equal(7, rivals.Select(r => r.Name).Distinct().Count());
    }

    [Fact]
    public void World_stage_rivals_come_from_seven_other_countries()
    {
        var rivals = StageCatalog.CreateRivals(TournamentStage.World, "BR", new Random(5));

        Assert.DoesNotContain(rivals, rival => rival.Origin == "BR");
        Assert.Equal(7, rivals.Select(r => r.Origin).Distinct().Count());
    }

    [Fact]
    public void Universal_stage_has_aliens_with_modifiers_and_the_boss()
    {
        var rivals = StageCatalog.CreateRivals(TournamentStage.Universal, "BR", new Random(5));

        Assert.All(rivals, rival => Assert.True(rival.IsAlien));
        Assert.All(rivals, rival => Assert.NotEqual(ArenaModifier.None, rival.Modifier));
        Assert.Contains(rivals, rival => rival.Name == NamePools.BossName);
    }

    [Fact]
    public void Stages_get_harder()
    {
        double AverageRating(TournamentStage stage) =>
            StageCatalog.CreateRivals(stage, "BR", new Random(9)).Average(r => r.Style.Rating);

        Assert.True(AverageRating(TournamentStage.National) > AverageRating(TournamentStage.Regional));
        Assert.True(AverageRating(TournamentStage.World) > AverageRating(TournamentStage.National));
        Assert.True(AverageRating(TournamentStage.Universal) > AverageRating(TournamentStage.World));
    }

    [Fact]
    public void Each_stage_changes_the_physics_not_only_the_rivals()
    {
        var regional = StageCatalog.Get(TournamentStage.Regional).Rules;
        var national = StageCatalog.Get(TournamentStage.National).Rules;
        var world = StageCatalog.Get(TournamentStage.World).Rules;

        Assert.True(regional.BallServeSpeed < national.BallServeSpeed);
        Assert.True(national.BallServeSpeed < world.BallServeSpeed);
        Assert.True(regional.PaddleHeight > national.PaddleHeight);
        Assert.True(national.PaddleHeight > world.PaddleHeight);
        Assert.True(world.PaddleInset > national.PaddleInset);
    }

    [Fact]
    public void Universal_path_brings_a_different_physics_each_round_and_chaos_at_the_end()
    {
        var bracket = NewBracket(TournamentStage.Universal, seed: 4);

        Assert.Equal(ArenaModifier.Gravity, bracket.PlayerMatch!.Opponent.Rival!.Modifier);
        var boss = StageCatalog.CreateRivals(TournamentStage.Universal, "BR", new Random(4))
            .Single(r => r.Name == NamePools.BossName);
        Assert.Equal(ArenaModifier.Chaos, boss.Modifier);

        var chaos = ArenaModifiers.Apply(MatchRules.Default, ArenaModifier.Chaos);
        Assert.Equal(2, chaos.BallCount);
        Assert.True(chaos.Gravity > 0f);
    }

    [Fact]
    public void Winning_a_stage_unlocks_the_next()
    {
        var career = new CareerProgress { Profile = Player };
        Assert.True(career.IsUnlocked(TournamentStage.Regional));
        Assert.False(career.IsUnlocked(TournamentStage.National));

        var bracket = career.OpenStage(TournamentStage.Regional, newSeed: 1);
        for (var i = 0; i < 3; i++)
        {
            bracket.RecordPlayerResult(true);
            career.Record(bracket);
        }

        Assert.True(career.HasTitle(TournamentStage.Regional));
        Assert.True(career.IsUnlocked(TournamentStage.National));
        Assert.False(career.IsUnlocked(TournamentStage.World));
        Assert.Null(career.CurrentRun);
    }

    [Fact]
    public void Opening_a_stage_in_progress_resumes_it()
    {
        var career = new CareerProgress { Profile = Player };
        var bracket = career.OpenStage(TournamentStage.Regional, newSeed: 10);
        bracket.RecordPlayerResult(true);
        career.Record(bracket);

        var resumed = career.OpenStage(TournamentStage.Regional, newSeed: 999);

        Assert.Equal(10, resumed.Seed);
        Assert.Equal(1, resumed.RoundsWon);
    }

    [Fact]
    public void Reset_erases_progress_but_keeps_the_profile()
    {
        var career = new CareerProgress { Profile = Player };
        career.Titles.Add(TournamentStage.Regional);
        career.OpenStage(TournamentStage.National, newSeed: 3);

        career.ResetProgress();

        Assert.Empty(career.Titles);
        Assert.Null(career.CurrentRun);
        Assert.Equal(Player, career.Profile);
        Assert.False(career.IsUnlocked(TournamentStage.National));
    }

    [Fact]
    public void Elimination_ends_the_run()
    {
        var career = new CareerProgress { Profile = Player };
        var bracket = career.OpenStage(TournamentStage.Regional, newSeed: 10);

        bracket.RecordPlayerResult(false);
        career.Record(bracket);

        Assert.Null(career.CurrentRun);
        Assert.Empty(career.Titles);
    }

    [Fact]
    public void Rules_against_an_alien_include_its_modifier()
    {
        var stage = StageCatalog.Get(TournamentStage.Universal);
        var rival = StageCatalog.CreateRivals(TournamentStage.Universal, "BR", new Random(1))
            .First(r => r.Modifier == ArenaModifier.MultiBall);

        Assert.Equal(2, stage.RulesAgainst(rival).BallCount);
    }
}
