using System.Collections.Generic;
using System.Linq;
using PaddleGrandMaster.Core;
using PaddleGrandMaster.Core.Controllers;
using PaddleGrandMaster.Rendering;

namespace PaddleGrandMaster.Input;

/// <summary>
/// Turns fingers into paddle commands. A finger on the left half is the height the paddle goes to;
/// a tap on the right half arms the boost, so neither thumb needs to look for a button. Apart
/// from the devices, so it can be unit tested.
/// </summary>
public sealed class TouchPaddle
{
    private int? _finger;

    /// <summary>Reads the fingers of one frame.</summary>
    /// <param name="touches">Fingers currently on the screen.</param>
    public PaddleCommand Read(IReadOnlyList<TouchPoint> touches)
    {
        // A finger that starts again with the same number is another finger.
        if (!touches.Any(touch => touch.Id == _finger && !touch.Started))
        {
            _finger = null;
        }

        var boost = false;
        foreach (var touch in touches.Where(touch => touch.Started && !TouchLayout.IsOnPause(touch.Position)))
        {
            if (TouchLayout.IsOnPaddleSide(touch.Position))
            {
                // The last finger wins: the thumb may land again before the other one leaves.
                _finger = touch.Id;
            }
            else
            {
                boost = true;
            }
        }

        var command = _finger is { } id
            ? PaddleCommand.MoveTo(touches.First(touch => touch.Id == id).Position.Y)
            : PaddleCommand.Idle;
        return command with { UseBoost = boost };
    }
}
