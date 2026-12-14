namespace PaddleGrandMaster.Core.Controllers;

/// <summary>
/// Anything that can drive a paddle: keyboard, mouse, gamepad or CPU.
/// The match never knows which one is behind each side, so they are interchangeable.
/// </summary>
public interface IPaddleController
{
    /// <summary>Decides what the paddle should do in this step.</summary>
    /// <param name="match">Read-only view of the match (balls, paddles, phase...).</param>
    /// <param name="side">Which paddle this controller drives.</param>
    /// <param name="deltaSeconds">Duration of the step.</param>
    PaddleCommand GetCommand(IMatchView match, Side side, float deltaSeconds);
}
