using TMPro;
using UnityEngine;

public class Score : MonoBehaviour
{
    public float playerScore;
    public int winScore = 10;
    public TextMeshProUGUI scoreText;
    public bool isGameWon;

    void Update()
    {
        if (isGameWon)
        {
            scoreText.text = "You won!";
        }
        else
        {
            scoreText.text = "Score: " + playerScore.ToString() + "/" + winScore.ToString();
        }
    }
}