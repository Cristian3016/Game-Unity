using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxLives = 3;
    [SerializeField] private float invulnerabilityTime = 1.5f;

    public int CurrentLives { get; private set; }
    public int DeathCount { get; private set; }

    private Rigidbody2D rb;
    private Vector2 spawnPosition;
    private float invulnerableUntil;
    private bool isDead;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spawnPosition = rb.position;
        CurrentLives = maxLives;
        DeathCount = 0;
    }

    public void SetCheckpoint(Vector2 position)
    {
        spawnPosition = position;
        Debug.Log("Checkpoint activado");
    }

    public void TakeDamage()
    {
        if (isDead || Time.time < invulnerableUntil)
            return;

        CurrentLives--;
        DeathCount++;

        Debug.Log("Vidas restantes: " + CurrentLives);
        Debug.Log("Muertes: " + DeathCount);

        if (CurrentLives <= 0)
        {
            isDead = true;
            GameOver();
            return;
        }

        Respawn();
    }

    private void Respawn()
    {
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.position = spawnPosition;

        invulnerableUntil = Time.time + invulnerabilityTime;
    }

    private void GameOver()
    {
        Debug.Log("Game Over");
        gameObject.SetActive(false);
    }
}