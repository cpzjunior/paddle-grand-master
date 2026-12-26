using System;
using Microsoft.Xna.Framework.Input;
using PaddleGrandMaster.Core;
using PaddleGrandMaster.Core.Controllers;
using PaddleGrandMaster.Settings;

namespace PaddleGrandMaster.Input;

/// <summary>Creates the controller that matches the player's chosen <see cref="ControlScheme"/>.</summary>
public static class PaddleControllerFactory
{
    /// <summary>Returns a controller for a scheme.</summary>
    /// <param name="scheme">Chosen device.</param>
    /// <param name="input">Shared input snapshot.</param>
    public static IPaddleController Create(ControlScheme scheme, InputState input) => scheme switch
    {
        ControlScheme.Mouse => new MousePaddleController(input),
        ControlScheme.Gamepad => new GamePadPaddleController(input),
        ControlScheme.Touch => new TouchPaddleController(input),
        _ => new KeyboardPaddleController(input),
    };
}

/// <summary>W/S or arrow keys move the paddle at full speed; Space arms the boost.</summary>
public sealed class KeyboardPaddleController : IPaddleController
{
    private readonly InputState _input;

    /// <summary>Creates the controller.</summary>
    /// <param name="input">Shared input snapshot.</param>
    public KeyboardPaddleController(InputState input)
    {
        _input = input;
    }

    /// <inheritdoc />
    public PaddleCommand GetCommand(IMatchView match, Side side, float deltaSeconds)
    {
        var direction = 0f;
        if (_input.IsDown(Keys.W) || _input.IsDown(Keys.Up))
        {
            direction -= 1f;
        }

        if (_input.IsDown(Keys.S) || _input.IsDown(Keys.Down))
        {
            direction += 1f;
        }

        var command = direction == 0f ? PaddleCommand.Idle : PaddleCommand.Move(direction);
        return command with { UseBoost = _input.Pressed(Keys.Space) };
    }
}

/// <summary>
/// The paddle chases the cursor, still limited by the paddle's max speed (no teleporting);
/// a left click arms the boost.
/// </summary>
public sealed class MousePaddleController : IPaddleController
{
    private readonly InputState _input;

    /// <summary>Creates the controller.</summary>
    /// <param name="input">Shared input snapshot.</param>
    public MousePaddleController(InputState input)
    {
        _input = input;
    }

    /// <inheritdoc />
    public PaddleCommand GetCommand(IMatchView match, Side side, float deltaSeconds) =>
        PaddleCommand.MoveTo(_input.MousePosition.Y) with { UseBoost = _input.LeftClicked };
}

/// <summary>The paddle goes to the height of a finger (see <see cref="TouchPaddle"/>).</summary>
public sealed class TouchPaddleController : IPaddleController
{
    private readonly InputState _input;
    private readonly TouchPaddle _paddle = new();

    /// <summary>Creates the controller.</summary>
    /// <param name="input">Shared input snapshot.</param>
    public TouchPaddleController(InputState input)
    {
        _input = input;
    }

    /// <inheritdoc />
    public PaddleCommand GetCommand(IMatchView match, Side side, float deltaSeconds) => _paddle.Read(_input.Touches);
}

/// <summary>
/// D-pad moves at full speed; the left stick moves proportionally to how far it is pushed;
/// A or X arms the boost.
/// </summary>
public sealed class GamePadPaddleController : IPaddleController
{
    private const float DeadZone = 0.2f;
    private readonly InputState _input;

    /// <summary>Creates the controller.</summary>
    /// <param name="input">Shared input snapshot.</param>
    public GamePadPaddleController(InputState input)
    {
        _input = input;
    }

    /// <inheritdoc />
    public PaddleCommand GetCommand(IMatchView match, Side side, float deltaSeconds) =>
        Movement() with { UseBoost = _input.Pressed(Buttons.A) || _input.Pressed(Buttons.X) };

    /// <summary>Paddle movement from the D-pad or the left stick.</summary>
    private PaddleCommand Movement()
    {
        if (_input.IsDown(Buttons.DPadUp))
        {
            return PaddleCommand.Move(-1f);
        }

        if (_input.IsDown(Buttons.DPadDown))
        {
            return PaddleCommand.Move(1f);
        }

        // Stick Y is positive when pushed up; screen Y grows downward.
        var stick = -_input.Pad.ThumbSticks.Left.Y;
        if (MathF.Abs(stick) < DeadZone)
        {
            return PaddleCommand.Idle;
        }

        // Rescale so movement starts smoothly right after the dead zone.
        var magnitude = (MathF.Abs(stick) - DeadZone) / (1f - DeadZone);
        return PaddleCommand.Move(MathF.Sign(stick) * magnitude);
    }
}
