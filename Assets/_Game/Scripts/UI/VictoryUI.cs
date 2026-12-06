using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class VictoryUI : MonoBehaviour
{
    [SerializeField] private TMP_Text levelsText;
    [SerializeField] private TMP_Text livesText;
    [SerializeField] private TMP_Text deathsText;
    [SerializeField] private TMP_Text finalScoreText;

    [SerializeField] private int totalLevels = 10;

    private void Start()
    {
        Time.timeScale = 1f;

        if (GameManager.Instance == null)
        {
            levelsText.text = $"LEVELS COMPLETED: 0/{totalLevels}";
            livesText.text = "LIVES REMAINING: 0";
            deathsText.text = "TOTAL DEATHS: 0";
            finalScoreText.text = "FINAL SCORE: 000000";
            return;
        }

        levelsText.text =
            $"LEVELS COMPLETED: {totalLevels}/{totalLevels}";

        livesText.text =
            $"LIVES REMAINING: {GameManager.Instance.CurrentLives}";

        deathsText.text =
            $"TOTAL DEATHS: {GameManager.Instance.TotalDeaths}";

        finalScoreText.text =
            $"FINAL SCORE: {GameManager.Instance.Score:000000}";
    }

    public void PlayAgain()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResetGame();
        }

        Time.timeScale = 1f;

        SceneManager.LoadScene("Level1_Redesign");
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene("MainMenu");
    }

    public void ExitGame()
    {
        Time.timeScale = 1f;

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}