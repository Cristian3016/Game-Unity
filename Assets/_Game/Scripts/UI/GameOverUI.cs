using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameObject background;
    [SerializeField] private TMP_Text continuesText;
    [SerializeField] private Button continueButton;

    private void Awake()
    {
        Hide();
    }

    public void Show()
    {
        if (LevelMusicController.Instance != null)
        {
            LevelMusicController.Instance.StopMusic();
        }

        if (GameManager.Instance != null)
        {
            if (continuesText != null)
            {
                continuesText.text =
                    $"CONTINUES LEFT: {GameManager.Instance.CurrentContinues:00}";
            }

            if (continueButton != null)
            {
                continueButton.interactable =
                    GameManager.Instance.CanContinue;
            }
        }

        background.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Hide()
    {
        background.SetActive(false);
        Time.timeScale = 1f;
    }

    public void ContinueGame()
    {
        if (GameManager.Instance == null)
            return;

        if (!GameManager.Instance.UseContinue())
            return;

        StopAudio();

        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void RestartGame()
    {
        StopAudio();

        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResetGame();
        }

        Time.timeScale = 1f;

        SceneManager.LoadScene("Level1_Redesign");
    }

    public void MainMenu()
    {
        StopAudio();

        Time.timeScale = 1f;

        SceneManager.LoadScene("MainMenu");
    }

    public void ExitGame()
    {
        StopAudio();

        Time.timeScale = 1f;

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void StopAudio()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopAllSounds();
        }

        if (LevelMusicController.Instance != null)
        {
            LevelMusicController.Instance.StopMusic();
        }
    }
}