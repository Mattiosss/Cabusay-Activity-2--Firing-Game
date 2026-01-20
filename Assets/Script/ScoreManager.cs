using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public TMP_Text scoreText;
    public TMP_Text highScoreText;

    private int score = 0;
    private int highScore = 0;

    public void AddScore(float distance)
    {
        int points = Mathf.RoundToInt(distance * 10);
        score += points;
        scoreText.text = "Score: " + score;
    }

    public void EndRound()
    {
        if (score > highScore)
        {
            highScore = score;
        }

        highScoreText.text = "High Score: " + highScore;
    }
}
