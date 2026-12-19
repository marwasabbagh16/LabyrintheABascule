using System;
using UnityEngine;

/// <summary>Arrivée : déclenche l'événement LevelCompleted écouté par le GameManager.</summary>
public class GoalTrigger : MonoBehaviour
{
    public static event Action LevelCompleted;

    private void OnTriggerEnter(Collider other)
    {
        Rigidbody body = other.attachedRigidbody;
        if (body != null && body.GetComponent<BallRespawn>() != null)
            LevelCompleted?.Invoke();
    }
}
