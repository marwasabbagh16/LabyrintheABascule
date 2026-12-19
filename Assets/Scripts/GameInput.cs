using UnityEngine.InputSystem;

/// <summary>
/// Définit les actions d'entrée une seule fois : clavier ET manette
/// déclenchent exactement les mêmes actions (« Tilt » et « Pause »).
/// </summary>
public static class GameInput
{
    public static InputAction CreateTilt()
    {
        var tilt = new InputAction("Tilt", InputActionType.Value, expectedControlType: "Vector2");

        // Clavier WASD
        tilt.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
        // Clavier AZERTY (ZQSD)
        tilt.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/z").With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/q").With("Right", "<Keyboard>/d");
        // Flèches
        tilt.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/upArrow").With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/leftArrow").With("Right", "<Keyboard>/rightArrow");
        // Manette
        tilt.AddBinding("<Gamepad>/leftStick");
        tilt.AddBinding("<Gamepad>/dpad");
        return tilt;
    }

    public static InputAction CreatePause()
    {
        var pause = new InputAction("Pause", InputActionType.Button);
        pause.AddBinding("<Keyboard>/escape");
        pause.AddBinding("<Keyboard>/p");
        pause.AddBinding("<Gamepad>/start");
        return pause;
    }
}
