using TMPro;
using UnityEngine;

public class Score : MonoBehaviour
{
    public float playerScore;
    public int playerLives = 3;
    public TextMeshProUGUI scoreText;
    public bool isGameWon;
    public bool isGameOver;

    void Update()
    {
        if (scoreText == null)
        {
            return;
        }

        if (isGameWon)
        {
            scoreText.text = "You won!";
        }
        else if (isGameOver)
        {
            scoreText.text = "Game Over! Press Space";
        }
        else
        {
            scoreText.text = "Score: " + playerScore.ToString() + "  |  Lives: " + playerLives.ToString();
        }
    }
}