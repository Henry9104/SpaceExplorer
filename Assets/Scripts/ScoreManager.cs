using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    public int Score { get; private set; } = 0; // Điểm hiện tại
    public TextMeshProUGUI scoreText; // Text UI để hiển thị điểm

    void Start()
    {
        UpdateScoreUI();
    }

    public void AddScore(int amount)
    {
        Score += amount;
        UpdateScoreUI();
        PlayerPrefs.SetInt("Score", Score);
    }

    public void ResetScore()
    {
        Score = 0;
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + Score;
        }
    }
}
