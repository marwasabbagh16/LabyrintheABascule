using UnityEngine;

/// <summary>
/// Remet la bille au dernier point de passage (tableau de Transform).
/// L'index 0 est le départ.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class BallRespawn : MonoBehaviour
{
    [SerializeField] private Transform[] checkpoints;
    [SerializeField] private float respawnHeight = 0.5f;
    [SerializeField] private float killY = -15f;

    private Rigidbody rb;
    private int current;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (checkpoints == null || checkpoints.Length == 0)
            Debug.LogError($"{name} : le tableau 'checkpoints' est vide (il faut au moins le départ).", this);
    }

    private void FixedUpdate()
    {
        // Filet de sécurité si la bille s'échappe du plateau
        if (rb.position.y < killY) Respawn();
    }

    public void SetCheckpoint(int index)
    {
        if (checkpoints == null || index < 0 || index >= checkpoints.Length) return;
        current = index;
    }

    public void Respawn()
    {
        if (checkpoints == null || checkpoints.Length == 0) return;
        Vector3 pos = checkpoints[current].position + Vector3.up * respawnHeight;
        rb.linearVelocity = Vector3.zero;       // Unity 6 (anciennement velocity)
        rb.angularVelocity = Vector3.zero;
        rb.position = pos;
        transform.position = pos;
    }
}
