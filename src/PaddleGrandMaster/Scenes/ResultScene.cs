using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using PaddleGrandMaster.Core;
using PaddleGrandMaster.Core.Events;
using PaddleGrandMaster.Rendering;
using PaddleGrandMaster.UI;

namespace PaddleGrandMaster.Scenes;

/// <summary>A button of the result screen: translation key and the scene it leads to.</summary>
/// <param name="LabelKey">Translation key of the label.</param>
/// <param name="Next">Builds the scene to show.</param>
public sealed record ResultAction(string LabelKey, Func<IScene> Next);

/// <summary>Shows who won and the score of every set, then offers the given actions.</summary>
public sealed class ResultScene : Scene
{
    private readonly MatchWon _result;
    private readonly string _opponentName;
    private readonly Menu _menu;

    /// <summary>Creates the result screen.</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="result">Outcome of the match.</param>
    /// <param name="opponentName">Name of the opponent.</param>
    /// <param name="actions">Buttons to offer (e.g. rematch, main menu, continue).</param>
    public ResultScene(GameServices services, MatchWon result, string opponentName, IReadOnlyList<ResultAction> actions)
        : base(services)
    {
        _result = result;
        _opponentName = opponentName;
        var firstAction = actions[0];
        _menu = new Menu { Top = 480f, OnBack = () => Services.Scenes.Switch(firstAction.Next()) };

        foreach (var action in actions)
        {
            _menu.Add(new ButtonItem(() => Text.Get(action.LabelKey), () => Services.Scenes.Switch(action.Next())));
        }
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        Services.Backdrop.Update(deltaSeconds);
        _menu.Update(Input, Services.Audio);
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        Services.Backdrop.Draw(renderer);
        var theme = renderer.Theme;

        var won = _result.Winner == Side.Left;
        renderer.DrawText(
            renderer.TitleFont,
            Text.Get(won ? "result.won" : "result.lost"),
            new Vector2(640f, 100f),
            won ? Services.PlayerColor : theme.Opponent,
            TextAlign.Center);

        renderer.DrawText(renderer.UiFont, $"{Text.Get("match.you")}  vs  {_opponentName}", new Vector2(640f, 200f), theme.TextDim, TextAlign.Center);

        var y = 260f;
        foreach (var set in _result.Sets)
        {
            var line = Text.Format("result.setLine", set.Number, set.LeftPoints, set.RightPoints);
            var color = set.Winner == Side.Left ? Services.PlayerColor : theme.Opponent;
            renderer.DrawText(renderer.UiFont, line, new Vector2(640f, y), color, TextAlign.Center);
            y += 42f;
        }

        _menu.Draw(renderer);
    }
}
