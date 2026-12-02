using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] private Transform respawnPoint;

    private bool isActivated;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isActivated || !collision.CompareTag("Player"))
            return;

        if (collision.TryGetComponent<PlayerHealth>(out var playerHealth))
        {
            if (respawnPoint == null)
                return;

            playerHealth.SetCheckpoint(respawnPoint.position);
            isActivated = true;
        }
    }
}
