using UnityEngine;

public class FruitManager : MonoBehaviour
{
    public int TotalFruits { get; private set; }
    public int CollectedFruits { get; private set; }

    public int RemainingFruits => TotalFruits - CollectedFruits;

    public bool AllFruitsCollected => RemainingFruits == 0;

    private void Awake()
    {
        TotalFruits = GetComponentsInChildren<FruitCollected>().Length;
        CollectedFruits = 0;
    }

    public void AllFruitsColleted()
    {
        if (AllFruitsCollected)
            return;

        CollectedFruits++;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayFruitCollect();
        }

        Debug.Log("Frutas: " + CollectedFruits + "/" + TotalFruits);

        if (AllFruitsCollected)
        {
            Debug.Log("No quedan frutas. Trofeo habilitado.");
        }
    }
}