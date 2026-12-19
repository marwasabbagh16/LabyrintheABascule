using UnityEngine;

/// <summary>Point de passage : mémorise son index dans le BallRespawn de la bille.</summary>
public class Checkpoint : MonoBehaviour
{
    [SerializeField] private int index = 1;

    private void OnTriggerEnter(Collider other)
    {
        Rigidbody body = other.attachedRigidbody;
        if (body != null && body.TryGetComponent(out BallRespawn ball))
            ball.SetCheckpoint(index);
    }
}
