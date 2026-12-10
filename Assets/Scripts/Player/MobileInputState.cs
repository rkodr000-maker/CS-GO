using UnityEngine;

/// <summary>
/// Frame-based input bridge shared by the generated touch HUD and PlayerMotor.
/// Look deltas and jump presses are consumed once by the player each frame.
/// </summary>
public static class MobileInputState
{
    public static bool ControlsAvailable { get; private set; }
    public static Vector2 Move { get; set; }
    private static Vector2 lookDelta;
    private static bool jumpPressed;

    public static void SetControlsAvailable(bool available)
    {
        ControlsAvailable = available;
        Move = Vector2.zero;
        lookDelta = Vector2.zero;
        jumpPressed = false;
    }

    public static void AddLookDelta(Vector2 delta)
    {
        lookDelta += delta;
    }

    public static Vector2 ConsumeLookDelta()
    {
        Vector2 value = lookDelta;
        lookDelta = Vector2.zero;
        return value;
    }

    public static void PressJump()
    {
        jumpPressed = true;
    }

    public static bool ConsumeJump()
    {
        bool value = jumpPressed;
        jumpPressed = false;
        return value;
    }
}
