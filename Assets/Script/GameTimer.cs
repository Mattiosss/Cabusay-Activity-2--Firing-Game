using UnityEngine;

public class GameTimer : MonoBehaviour
{
    public float gameTime = 60f;
    public ScoreManager scoreManager;

    void Update()
    {
        gameTime -= Time.deltaTime;

        if (gameTime <= 0)
        {
            scoreManager.EndRound();
            Time.timeScale = 0f;
        }
    }
}
