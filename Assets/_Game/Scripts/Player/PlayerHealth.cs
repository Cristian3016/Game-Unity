using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxLives = 3;
    [SerializeField] private float invulnerabilityTime = 1.5f;
    [SerializeField] private GameOverUI gameOverUI;

    public int CurrentLives => GameManager.Instance != null
        ? GameManager.Instance.CurrentLives
        : localLives;

    public int DeathCount => GameManager.Instance != null
        ? GameManager.Instance.TotalDeaths
        : localDeaths;

    private Rigidbody2D rb;
    private Vector2 spawnPosition;
    private float invulnerableUntil;
    private bool isDead;
    private int localLives;
    private int localDeaths;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spawnPosition = rb.position;
        localLives = maxLives;
        localDeaths = 0;
    }

    public void SetCheckpoint(Vector2 position)
    {
        if (spawnPosition == position)
            return;

        spawnPosition = position;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayCheckpoint();
        }

        Debug.Log("Checkpoint activado");
    }

    public void TakeDamage()
    {
        if (isDead || CurrentLives <= 0 || Time.time < invulnerableUntil)
            return;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.LoseLife();
        }
        else
        {
            localLives--;
            localDeaths++;
        }

        Debug.Log("Vidas restantes: " + CurrentLives);
        Debug.Log("Muertes: " + DeathCount);

        if (CurrentLives <= 0)
        {
            isDead = true;
            GameOver();
            return;
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayDamage();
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

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayGameOver();
        }

        if (gameOverUI != null)
        {
            gameOverUI.Show();
        }

        gameObject.SetActive(false);
    }
}