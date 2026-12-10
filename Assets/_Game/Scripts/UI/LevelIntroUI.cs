using UnityEngine;
using TMPro;

public class LevelIntroUI : MonoBehaviour
{
    [SerializeField] private GameObject background;
    [SerializeField] private TMP_Text levelNumberText;
    [SerializeField] private TMP_Text levelNameText;

    [SerializeField] private int levelNumber = 1;
    [SerializeField] private string levelName = "FIRST STEPS";

    private void Start()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RegisterLevelStart();
        }

        levelNumberText.text = $"LEVEL {levelNumber:00}";
        levelNameText.text = levelName;

        Show();
    }

    public void Show()
    {
        background.SetActive(true);
        Time.timeScale = 0f;
    }

    public void StartLevel()
    {
        background.SetActive(false);
        Time.timeScale = 1f;
    }
}