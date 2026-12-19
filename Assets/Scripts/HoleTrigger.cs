using UnityEngine;

/// <summary>Trigger sous un trou : replace la bille au dernier point de passage.</summary>
public class HoleTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Rigidbody body = other.attachedRigidbody;
        if (body != null && body.TryGetComponent(out BallRespawn ball))
            ball.Respawn();
    }
}
