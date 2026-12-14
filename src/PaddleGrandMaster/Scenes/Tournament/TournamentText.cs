using PaddleGrandMaster.Core;
using PaddleGrandMaster.Core.Tournament;
using PaddleGrandMaster.Localization;

namespace PaddleGrandMaster.Scenes.Tournament;

/// <summary>Turns tournament data into display texts, in one place for every tournament screen.</summary>
public static class TournamentText
{
    /// <summary>Translated name of a stage.</summary>
    /// <param name="text">Translations.</param>
    /// <param name="stage">The stage.</param>
    public static string StageName(Localizer text, TournamentStage stage) => text.Get($"stage.{stage}");

    /// <summary>Translated name of a round.</summary>
    /// <param name="text">Translations.</param>
    /// <param name="round">The round.</param>
    public static string RoundName(Localizer text, RoundKind round) => text.Get($"round.{round}");

    /// <summary>Translated name of a country.</summary>
    /// <param name="text">Translations.</param>
    /// <param name="countryCode">Two-letter code.</param>
    public static string CountryName(Localizer text, string countryCode) => text.Get($"country.{countryCode}");

    /// <summary>Translated name of an arena modifier.</summary>
    /// <param name="text">Translations.</param>
    /// <param name="modifier">The modifier.</param>
    public static string ModifierName(Localizer text, ArenaModifier modifier) => text.Get($"modifier.{modifier}");

    /// <summary>"Name (BR)" for humans, "Name (Vega)" for aliens.</summary>
    /// <param name="entrant">A bracket entrant.</param>
    public static string WithOrigin(Entrant entrant) => $"{entrant.Name} ({entrant.Origin})";
}
