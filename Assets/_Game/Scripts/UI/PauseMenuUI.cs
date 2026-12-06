using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class PauseMenuUI : MonoBehaviour
{
    [SerializeField] private GameObject background;
    [SerializeField] private TMP_Text pauseTitle;
    [SerializeField] private float blinkSpeed = 3f;

    private bool isPaused;
    private float blinkTime;

    private void Awake()
    {
        background.SetActive(false);
        isPaused = false;
    }

    private void Update()
    {
        if (GameManager.Instance != null &&
            GameManager.Instance.IsGameOver)
            return;

#if ENABLE_INPUT_SYSTEM
        bool escapePressed = Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame;
#else
        bool escapePressed = Input.GetKeyDown(KeyCode.Escape);
#endif

        if (escapePressed)
        {
            if (isPaused)
                ResumeGame();
            else if (Time.timeScale > 0f)
                PauseGame();
        }

        if (isPaused)
        {
            blinkTime += Time.unscaledDeltaTime * blinkSpeed;

            Color color = pauseTitle.color;

            color.a = Mathf.Lerp(
                0.15f,
                1f,
                (Mathf.Cos(blinkTime) + 1f) / 2f
            );

            pauseTitle.color = color;
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        blinkTime = 0f;
        background.SetActive(true);
        Time.timeScale = 0f;

        if (LevelMusicController.Instance != null)
        {
            LevelMusicController.Instance.PauseMusic();
        }
    }

    public void ResumeGame()
    {
        isPaused = false;
        background.SetActive(false);
        Time.timeScale = 1f;

        if (LevelMusicController.Instance != null)
        {
            LevelMusicController.Instance.ResumeMusic();
        }
    }

    public void ReturnToMainMenu()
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