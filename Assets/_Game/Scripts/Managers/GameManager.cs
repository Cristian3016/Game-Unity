using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private int maxLives = 3;

    public int MaxLives => maxLives;
    public int CurrentLives { get; private set; }
    public int TotalDeaths { get; private set; }
    public int Score { get; private set; }
    public bool IsGameOver => CurrentLives <= 0;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        ResetGame();
    }

    public void LoseLife()
    {
        if (IsGameOver)
            return;

        CurrentLives--;
        TotalDeaths++;
    }

    public void AddScore(int points)
    {
        if (points <= 0 || IsGameOver)
            return;

        Score += points;
    }

    public void ResetGame()
    {
        CurrentLives = maxLives;
        TotalDeaths = 0;
        Score = 0;
    }
}