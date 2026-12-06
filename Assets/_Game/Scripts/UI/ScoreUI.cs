using UnityEngine;
using TMPro;

[RequireComponent(typeof(TMP_Text))]
public class ScoreUI : MonoBehaviour
{
    private TMP_Text scoreText;
    private int lastScore = -1;

    private void Awake()
    {
        scoreText = GetComponent<TMP_Text>();
    }

    private void Update()
    {
        if (GameManager.Instance == null)
            return;

        int currentScore = GameManager.Instance.Score;

        if (currentScore == lastScore)
            return;

        lastScore = currentScore;

        scoreText.text = $"SCORE: {currentScore:000000}";
    }
}