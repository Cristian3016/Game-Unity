using UnityEngine;
using TMPro;

public class FruitsHUD : MonoBehaviour
{
    [SerializeField] private FruitManager fruitManager;
    [SerializeField] private TMP_Text fruitsText;

    private void Update()
    {
        if (fruitManager == null || fruitsText == null)
            return;

        fruitsText.text = $"{fruitManager.CollectedFruits}/{fruitManager.TotalFruits}";
    }
}