using System;
using System.Collections.Generic;
using System.Linq;
using PaddleGrandMaster.Core.Controllers;

namespace PaddleGrandMaster.Core.Tournament;

/// <summary>The four steps of the player's career, in unlock order.</summary>
public enum TournamentStage
{
    /// <summary>Local amateurs from the player's country. The beginner stage: slow ball, big paddles.</summary>
    Regional,

    /// <summary>The best of the player's country.</summary>
    National,

    /// <summary>Champions from all over the world: fast ball, short paddles, less room.</summary>
    World,

    /// <summary>Against aliens, with altered physics in every match (each alien's home-arena modifier).</summary>
    Universal,
}

/// <summary>A CPU competitor of a tournament.</summary>
/// <param name="Name">Display name (never translated).</param>
/// <param name="Origin">Country code (e.g. "BR") for humans, or a planet name for aliens.</param>
/// <param name="IsAlien">True if <paramref name="Origin"/> is a planet instead of a country code.</param>
/// <param name="Style">How it plays.</param>
/// <param name="Modifier">Special rule applied when you play against it.</param>
public sealed record Rival(string Name, string Origin, bool IsAlien, CpuProfile Style, ArenaModifier Modifier = ArenaModifier.None);

/// <summary>Rules and rivals of one stage.</summary>
/// <param name="Stage">Which stage.</param>
/// <param name="Rules">Base rules of every match in the stage.</param>
public sealed record StageDefinition(TournamentStage Stage, MatchRules Rules)
{
    /// <summary>Number of competitors in the bracket, player included.</summary>
    public const int BracketSize = 8;

    /// <summary>Rules of a match against a specific rival (adds its home-arena modifier).</summary>
    /// <param name="rival">The opponent.</param>
    public MatchRules RulesAgainst(Rival rival) => ArenaModifiers.Apply(Rules, rival.Modifier);
}

/// <summary>Design data of every stage: rules, difficulty bands and rival generation.</summary>
public static class StageCatalog
{
    /// <summary>Ranges a stage's rival profiles are drawn from: weakest values first, strongest second.</summary>
    private sealed record SkillBand(
        (float Weak, float Strong) ReactionTime,
        (float Weak, float Strong) SpeedScale,
        (float Weak, float Strong) AimError,
        float PredictsFrom,
        (float Weak, float Strong) EdgeBias,
        bool UsesBoost = true);

    private static readonly Dictionary<TournamentStage, SkillBand> Bands = new()
    {
        // Never predicts bounces (PredictsFrom above 1), never aims for the edges, never uses boost.
        [TournamentStage.Regional] = new((0.48f, 0.36f), (0.40f, 0.55f), (80f, 60f), 1.1f, (0f, 0f), UsesBoost: false),
        [TournamentStage.National] = new((0.30f, 0.20f), (0.62f, 0.80f), (48f, 34f), 0.5f, (0f, 0.25f)),
        [TournamentStage.World] = new((0.19f, 0.11f), (0.80f, 0.95f), (34f, 25f), 0f, (0.15f, 0.45f)),
        [TournamentStage.Universal] = new((0.14f, 0.08f), (0.88f, 1.00f), (30f, 22f), 0f, (0.25f, 0.55f)),
    };

    /// <summary>
    /// Home-arena modifier of each alien, weakest first. The player meets the weakest rival in
    /// the quarterfinal, a middle one in the semifinal and a strong one in the final, so every
    /// round brings a different physics, ending with the boss's chaos.
    /// </summary>
    private static readonly ArenaModifier[] AlienModifiers =
    {
        ArenaModifier.Gravity, ArenaModifier.Gravity,
        ArenaModifier.ShrinkingPaddles, ArenaModifier.ShrinkingPaddles,
        ArenaModifier.MultiBall, ArenaModifier.MultiBall,
        ArenaModifier.Chaos,
    };

    /// <summary>Returns the definition of a stage.</summary>
    /// <param name="stage">Which stage.</param>
    /// <remarks>
    /// Each stage changes more than the rivals, so it feels like a new level:
    /// <list type="table">
    /// <item><term>Regional</term><description>one set, slow ball that barely speeds up, long paddles.</description></item>
    /// <item><term>National</term><description>best of 3, standard ball and paddles.</description></item>
    /// <item><term>World</term><description>best of 3, fast ball, short paddles closer to the center.</description></item>
    /// <item><term>Universal</term><description>fast ball, standard paddles, plus each alien's altered physics.</description></item>
    /// </list>
    /// </remarks>
    public static StageDefinition Get(TournamentStage stage) => stage switch
    {
        TournamentStage.Regional => new(stage, MatchRules.Default with
        {
            SetsToWin = 1,
            BallServeSpeed = 320f,
            BallSpeedIncreasePerHit = 18f,
            BallMaxSpeed = 700f,
            PaddleHeight = 150f,
        }),
        TournamentStage.National => new(stage, MatchRules.Default with
        {
            BallServeSpeed = 400f,
            BallSpeedIncreasePerHit = 32f,
            BallMaxSpeed = 950f,
        }),
        TournamentStage.World => new(stage, MatchRules.Default with
        {
            BallServeSpeed = 480f,
            BallSpeedIncreasePerHit = 45f,
            BallMaxSpeed = 1200f,
            PaddleHeight = 95f,
            PaddleInset = 110f,
        }),
        TournamentStage.Universal => new(stage, MatchRules.Default with
        {
            BallServeSpeed = 480f,
            BallSpeedIncreasePerHit = 45f,
            BallMaxSpeed = 1200f,
            PaddleHeight = 100f,
        }),
        _ => throw new ArgumentOutOfRangeException(nameof(stage), stage, "Unknown stage."),
    };

    /// <summary>
    /// Creates the 7 rivals of a stage, weakest first. Regional and national rivals come from
    /// the player's country; world rivals from other countries; universal ones are aliens.
    /// </summary>
    /// <param name="stage">Which stage.</param>
    /// <param name="playerCountry">Country code of the player.</param>
    /// <param name="random">Source of randomness (seeded, so a bracket can be rebuilt from its seed).</param>
    public static IReadOnlyList<Rival> CreateRivals(TournamentStage stage, string playerCountry, Random random)
    {
        const int count = StageDefinition.BracketSize - 1;
        var band = Bands[stage];
        var rivals = new List<Rival>(count);
        var usedNames = new HashSet<string>();
        var player = CountryCatalog.Find(playerCountry);
        var foreignCountries = CountryCatalog.All.Where(c => c.Code != player.Code).OrderBy(_ => random.Next()).ToList();
        var planets = NamePools.Planets.OrderBy(_ => random.Next()).ToList();
        var aliens = NamePools.AlienNames.OrderBy(_ => random.Next()).ToList();

        for (var i = 0; i < count; i++)
        {
            // Skill grows with the index, with some randomness inside each slot.
            var skill = (i + (float)random.NextDouble()) / count;
            var style = CreateStyle($"{stage}-{i}", band, skill);

            var rival = stage switch
            {
                TournamentStage.Universal when i == count - 1 =>
                    new Rival(NamePools.BossName, NamePools.BossOrigin, true, style, AlienModifiers[i]),
                TournamentStage.Universal =>
                    new Rival(aliens[i], planets[i % planets.Count], true, style, AlienModifiers[i]),
                TournamentStage.World =>
                    CreateHuman(foreignCountries[i % foreignCountries.Count], style, random, usedNames),
                _ => CreateHuman(player, style, random, usedNames),
            };

            usedNames.Add(rival.Name);
            rivals.Add(rival);
        }

        return rivals;
    }

    /// <summary>Picks a name not used yet in this bracket.</summary>
    private static Rival CreateHuman(Country country, CpuProfile style, Random random, HashSet<string> usedNames)
    {
        string name;
        do
        {
            name = NamePools.RandomName(country.Culture, random);
        }
        while (usedNames.Contains(name));

        return new Rival(name, country.Code, false, style);
    }

    /// <summary>Interpolates every trait of the band according to the skill (0 = weakest, 1 = strongest).</summary>
    private static CpuProfile CreateStyle(string id, SkillBand band, float skill) => new(
        id,
        Lerp(band.ReactionTime, skill),
        Lerp(band.SpeedScale, skill),
        Lerp(band.AimError, skill),
        skill >= band.PredictsFrom,
        Lerp(band.EdgeBias, skill),
        band.UsesBoost);

    /// <summary>Linear interpolation between the weak and strong ends of a range.</summary>
    private static float Lerp((float Weak, float Strong) range, float t) =>
        range.Weak + (range.Strong - range.Weak) * Math.Clamp(t, 0f, 1f);
}
