using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameObject background;

    private void Awake()
    {
        Hide();
    }

    public void Show()
    {
        background.SetActive(true);
        Time.timeScale = 0f;

        if (LevelMusicController.Instance != null)
        {
            LevelMusicController.Instance.StopMusic();
        }
    }

    public void Hide()
    {
        background.SetActive(false);
        Time.timeScale = 1f;
    }

    public void RestartGame()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResetGame();
        }

        Time.timeScale = 1f;

        SceneManager.LoadScene("Level1_Redesign");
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