using UnityEngine;

public class LevelEnd : MonoBehaviour
{
    [SerializeField] private FruitManager fruitManager;
    [SerializeField] private LevelCompleteUI levelCompleteUI;
    [SerializeField] private string nextLevelName = "Level2";

    private bool levelCompleted;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (levelCompleted || !collision.CompareTag("Player"))
            return;

        if (GameManager.Instance == null ||
            GameManager.Instance.IsGameOver)
            return;

        if (fruitManager == null || levelCompleteUI == null)
        {
            Debug.LogWarning("Referencias del nivel no asignadas.");
            return;
        }

        if (!fruitManager.AllFruitsCollected)
        {
            Debug.Log("Frutas pendientes: " + fruitManager.RemainingFruits);
            return;
        }

        levelCompleted = true;

        if (LevelMusicController.Instance != null)
        {
            LevelMusicController.Instance.StopMusic();
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayLevelComplete();
        }

        levelCompleteUI.Show(fruitManager, nextLevelName);

        Debug.Log("Nivel completado");
    }
}