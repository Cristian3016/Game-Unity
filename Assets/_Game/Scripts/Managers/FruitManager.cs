using UnityEngine;

public class FruitManager : MonoBehaviour
{
    [SerializeField] private int pointsPerFruit = 100;
    [SerializeField] private FloatingScore floatingScorePrefab;
    [SerializeField] private float floatingScoreOffset = 0.4f;

    public int TotalFruits { get; private set; }
    public int CollectedFruits { get; private set; }

    public int RemainingFruits => TotalFruits - CollectedFruits;

    public bool AllFruitsCollected => RemainingFruits == 0;

    private void Awake()
    {
        TotalFruits = GetComponentsInChildren<FruitCollected>().Length;
        CollectedFruits = 0;
    }

    public void AllFruitsColleted(Vector3 fruitPosition)
    {
        if (AllFruitsCollected)
            return;

        CollectedFruits++;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore(pointsPerFruit);
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayFruitCollect();
        }

        if (floatingScorePrefab != null)
        {
            Vector3 spawnPosition = fruitPosition
                + Vector3.up * floatingScoreOffset;

            FloatingScore floatingScore = Instantiate(
                floatingScorePrefab,
                spawnPosition,
                Quaternion.identity
            );

            floatingScore.Initialize(pointsPerFruit);
        }

        Debug.Log("Frutas: " + CollectedFruits + "/" + TotalFruits);

        if (AllFruitsCollected)
        {
            Debug.Log("No quedan frutas. Trofeo habilitado.");
        }
    }
}