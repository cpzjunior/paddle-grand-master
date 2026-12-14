using System;
using PaddleGrandMaster.Core;
using PaddleGrandMaster.Core.Controllers;
using PaddleGrandMaster.Core.Events;

namespace PaddleGrandMaster.Scenes;

/// <summary>Background decoration of the court.</summary>
public enum ArenaStyle
{
    /// <summary>Plain background.</summary>
    Classic,

    /// <summary>Twinkling stars, for the universal stage.</summary>
    Space,
}

/// <summary>
/// Everything a <see cref="MatchScene"/> needs to know: rules, who the opponent is and what
/// happens afterwards. Quick matches and tournament matches differ only in this object.
/// </summary>
/// <param name="Rules">Rules of the match.</param>
/// <param name="OpponentName">Name shown on the scoreboard.</param>
/// <param name="OpponentStyle">How the CPU plays.</param>
/// <param name="Caption">Optional line under the court (e.g. "Semifinal · Double ball").</param>
/// <param name="OnFinished">Builds the scene to show when the match ends.</param>
/// <param name="Arena">Background decoration.</param>
public sealed record MatchSetup(
    MatchRules Rules,
    string OpponentName,
    CpuProfile OpponentStyle,
    string? Caption,
    Func<MatchWon, IScene> OnFinished,
    ArenaStyle Arena = ArenaStyle.Classic);
