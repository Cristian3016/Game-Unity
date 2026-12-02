using UnityEngine;

public class LivesHUD : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private GameObject[] hearts;

    private void Update()
    {
        if (playerHealth == null)
            return;

        for (int i = 0; i < hearts.Length; i++)
        {
            if (hearts[i] != null)
                hearts[i].SetActive(i < playerHealth.CurrentLives);
        }
    }
}
