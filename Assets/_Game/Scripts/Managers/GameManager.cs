using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private int maxLives = 3;
    [SerializeField] private int maxContinues = 3;

    public int MaxLives => maxLives;
    public int MaxContinues => maxContinues;

    public int CurrentLives { get; private set; }
    public int CurrentContinues { get; private set; }
    public int TotalDeaths { get; private set; }
    public int TotalContinuesUsed { get; private set; }
    public int Score { get; private set; }
    public int LevelStartScore { get; private set; }

    public bool IsGameOver => CurrentLives <= 0;
    public bool CanContinue => IsGameOver && CurrentContinues > 0;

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

    public void RegisterLevelStart()
    {
        LevelStartScore = Score;
    }

    public bool UseContinue()
    {
        if (!CanContinue)
            return false;

        CurrentContinues--;
        TotalContinuesUsed++;

        CurrentLives = maxLives;
        Score = LevelStartScore;

        return true;
    }

    public void ResetGame()
    {
        CurrentLives = maxLives;
        CurrentContinues = maxContinues;

        TotalDeaths = 0;
        TotalContinuesUsed = 0;

        Score = 0;
        LevelStartScore = 0;
    }
}