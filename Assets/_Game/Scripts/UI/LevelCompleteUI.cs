using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class LevelCompleteUI : MonoBehaviour
{
    [SerializeField] private GameObject background;
    [SerializeField] private TMP_Text levelNumberText;
    [SerializeField] private TMP_Text fruitsText;
    [SerializeField] private TMP_Text livesText;
    [SerializeField] private TMP_Text bonusText;
    [SerializeField] private TMP_Text totalScoreText;

    [SerializeField] private int levelNumber = 1;
    [SerializeField] private int levelBonus = 500;

    private string nextLevelName;
    private bool isCompleted;

    private void Awake()
    {
        background.SetActive(false);
    }

    public void Show(FruitManager fruitManager, string nextLevel)
    {
        if (isCompleted || fruitManager == null || GameManager.Instance == null)
            return;

        if (!fruitManager.AllFruitsCollected || GameManager.Instance.IsGameOver)
            return;

        isCompleted = true;
        nextLevelName = nextLevel;

        GameManager.Instance.AddScore(levelBonus);

        levelNumberText.text = $"LEVEL {levelNumber:00}";

        fruitsText.text =
            $"FRUITS COLLECTED: {fruitManager.CollectedFruits}/{fruitManager.TotalFruits}";

        livesText.text =
            $"LIVES REMAINING: {GameManager.Instance.CurrentLives}";

        bonusText.text = $"LEVEL BONUS: +{levelBonus}";

        totalScoreText.text =
            $"TOTAL SCORE: {GameManager.Instance.Score:000000}";

        background.SetActive(true);

        Time.timeScale = 0f;
    }

    public void NextLevel()
    {
        if (!isCompleted || string.IsNullOrEmpty(nextLevelName))
            return;

        if (!Application.CanStreamedLevelBeLoaded(nextLevelName))
        {
            Debug.LogWarning("El siguiente nivel no está disponible.");
            return;
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopAllSounds();
        }

        Time.timeScale = 1f;

        SceneManager.LoadScene(nextLevelName);
    }

    public void MainMenu()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopAllSounds();
        }

        Time.timeScale = 1f;

        SceneManager.LoadScene("MainMenu");
    }
}