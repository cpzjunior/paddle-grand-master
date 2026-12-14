using System.Collections.Generic;

namespace PaddleGrandMaster.Core.Tournament;

/// <summary>Who the player is in the tournament.</summary>
/// <param name="Name">Display name.</param>
/// <param name="CountryCode">Two-letter country code.</param>
public sealed record PlayerProfile(string Name, string CountryCode)
{
    /// <summary>Longest name accepted (keeps it readable in the bracket).</summary>
    public const int MaxNameLength = 14;
}

/// <summary>A stage in progress: enough data to rebuild its bracket with <see cref="Bracket.Restore"/>.</summary>
public sealed class StageRun
{
    /// <summary>Stage being played.</summary>
    public TournamentStage Stage { get; set; }

    /// <summary>Seed of the bracket.</summary>
    public int Seed { get; set; }

    /// <summary>Matches already won.</summary>
    public int RoundsWon { get; set; }
}

/// <summary>
/// Everything the tournament remembers between sessions: profile, titles and the stage in
/// progress. It is saved as JSON, which is why it uses simple settable properties.
/// </summary>
public sealed class CareerProgress
{
    /// <summary>The player's profile, or null before it is created.</summary>
    public PlayerProfile? Profile { get; set; }

    /// <summary>Stages already won.</summary>
    public List<TournamentStage> Titles { get; set; } = new();

    /// <summary>The stage being played, if any.</summary>
    public StageRun? CurrentRun { get; set; }

    /// <summary>A stage is unlocked if it is the first one or the previous one was won.</summary>
    /// <param name="stage">Stage to check.</param>
    public bool IsUnlocked(TournamentStage stage) =>
        stage == TournamentStage.Regional || Titles.Contains(stage - 1);

    /// <summary>True if the stage was already won at least once.</summary>
    /// <param name="stage">Stage to check.</param>
    public bool HasTitle(TournamentStage stage) => Titles.Contains(stage);

    /// <summary>
    /// Returns the bracket of a stage: the saved one if that stage is in progress, otherwise
    /// a newly drawn one (which replaces any other run in progress).
    /// </summary>
    /// <param name="stage">Stage to play.</param>
    /// <param name="newSeed">Seed used if a new bracket must be drawn.</param>
    public Bracket OpenStage(TournamentStage stage, int newSeed)
    {
        var profile = Profile ?? new PlayerProfile("Player", CountryCatalog.Fallback.Code);
        var definition = StageCatalog.Get(stage);

        if (CurrentRun is { } run && run.Stage == stage)
        {
            return Bracket.Restore(definition, profile, run.Seed, run.RoundsWon);
        }

        CurrentRun = new StageRun { Stage = stage, Seed = newSeed };
        return new Bracket(definition, profile, newSeed);
    }

    /// <summary>Erases titles and the stage in progress, keeping the profile (name and country).</summary>
    public void ResetProgress()
    {
        Titles.Clear();
        CurrentRun = null;
    }

    /// <summary>Updates the career after a player match: saves progress, grants titles, ends runs.</summary>
    /// <param name="bracket">Bracket that just recorded a result.</param>
    public void Record(Bracket bracket)
    {
        switch (bracket.Status)
        {
            case BracketStatus.Champion:
                if (!Titles.Contains(bracket.Stage.Stage))
                {
                    Titles.Add(bracket.Stage.Stage);
                }

                CurrentRun = null;
                break;

            case BracketStatus.Eliminated:
                CurrentRun = null;
                break;

            default:
                CurrentRun = new StageRun { Stage = bracket.Stage.Stage, Seed = bracket.Seed, RoundsWon = bracket.RoundsWon };
                break;
        }
    }
}
