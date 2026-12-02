using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelEnd : MonoBehaviour
{
    [SerializeField] private FruitManager fruitManager;
    [SerializeField] private string nextLevelName = "Level2";

    private bool levelCompleted;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (levelCompleted || !collision.CompareTag("Player"))
            return;

        if (fruitManager == null)
        {
            Debug.LogWarning("FruitManager no asignado.");
            return;
        }

        if (!fruitManager.AllFruitsCollected)
        {
            Debug.Log("Frutas pendientes: " + fruitManager.RemainingFruits);
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(nextLevelName))
        {
            Debug.LogWarning("El siguiente nivel no está disponible.");
            return;
        }

        levelCompleted = true;

        Debug.Log("Nivel completado");

        SceneManager.LoadScene(nextLevelName);
    }
}