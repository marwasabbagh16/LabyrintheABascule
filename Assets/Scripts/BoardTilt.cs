using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Incline le plateau avec l'action « Tilt », limité à ±15°.
/// Les angles sont stockés en degrés (pitch / roll) puis convertis en quaternion :
/// on ne lit JAMAIS transform.eulerAngles pour les modifier (ambigu / gimbal).
/// Le plateau est un Rigidbody cinématique déplacé avec MoveRotation dans FixedUpdate.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class BoardTilt : MonoBehaviour
{
    [SerializeField] private float maxAngle = 15f;      // limite en degrés
    [SerializeField] private float rotateSpeed = 40f;   // degrés par seconde

    private Rigidbody rb;
    public bool UseExternalInput;
    public Vector2 ExternalInput;
    private InputAction tilt;
    private Quaternion baseRotation;
    private float pitch;   // rotation autour de X
    private float roll;    // rotation autour de Z

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (!rb.isKinematic)
            Debug.LogError($"{name} : le Rigidbody du plateau doit être cinématique.", this);
        baseRotation = rb.rotation;
        tilt = GameInput.CreateTilt();
    }

    private void OnEnable() => tilt.Enable();
    private void OnDisable() => tilt.Disable();
    private void OnDestroy() => tilt.Dispose();

    private void FixedUpdate()
    {
        Vector2 input = tilt.ReadValue<Vector2>();

        // Haut = le fond du plateau descend (pitch +) ; droite = le côté droit descend (roll -)
        float targetPitch = Mathf.Clamp(input.y * maxAngle, -maxAngle, maxAngle);
        float targetRoll = Mathf.Clamp(-input.x * maxAngle, -maxAngle, maxAngle);

        float step = rotateSpeed * Time.fixedDeltaTime;
        pitch = Mathf.MoveTowards(pitch, targetPitch, step);
        roll = Mathf.MoveTowards(roll, targetRoll, step);

        rb.MoveRotation(baseRotation * Quaternion.Euler(pitch, 0f, roll));
    }
}
