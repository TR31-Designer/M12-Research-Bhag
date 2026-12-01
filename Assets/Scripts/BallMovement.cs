using UnityEngine;

public class BallMovement : MonoBehaviour
{
    public Rigidbody2D rb;
    public float speed;
    public Score score;
    public Transform paddle;
    public BlockGrid grid;
    public RedBallSpawner redBallSpawner;
    public int startingLives = 3;

    private bool isMoving = false;
    private bool isWon = false;
    private bool isGameOver = false;

    void Start()
    {
        StartNewGame();
    }

    void StartNewGame()
    {
        score.playerScore = 0;
        score.playerLives = startingLives;
        score.isGameWon = false;
        score.isGameOver = false;

        isWon = false;
        isGameOver = false;

        grid.CreateGrid();
        PrepareBall();
    }

    void PrepareBall()
    {
        isMoving = false;

        if (redBallSpawner != null)
        {
            redBallSpawner.isSpawningActive = false;
            redBallSpawner.ClearAllRedBalls();
        }

        transform.position = new Vector2(0, -3);
        paddle.position = new Vector2(0, -4);
        rb.linearVelocity = Vector2.zero;
    }

    void StartBallMove()
    {
        if (isWon || isGameOver)
        {
            return;
        }

        isMoving = true;
        float xMove = 1f;
        float yMove = 1f;
        Vector2 direction = new Vector2(xMove, yMove).normalized * speed;
        rb.linearVelocity = direction;

        if (redBallSpawner != null)
        {
            redBallSpawner.isSpawningActive = true;
        }
    }

    void Update()
    {
        if (isWon || isGameOver)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                StartNewGame();
            }
            return;
        }

        // Press Space to launch the ball
        if (!isMoving && Input.GetKeyDown(KeyCode.Space))
        {
            StartBallMove();
        }

        // Lose a life and reset the white ball if it falls below the bottom
        if (transform.position.y < -5f)
        {
            LoseLife();
        }
    }

    public void OnPlayerHitByRedBall()
    {
        if (!isWon && !isGameOver)
        {
            SubtractLifeOnly();
        }
    }

    void SubtractLifeOnly()
    {
        score.playerLives--;

        if (score.playerLives <= 0)
        {
            score.playerLives = 0;
            TriggerGameOver();
        }
    }

    void LoseLife()
    {
        score.playerLives--;

        if (score.playerLives <= 0)
        {
            score.playerLives = 0;
            TriggerGameOver();
        }
        else
        {
            PrepareBall();
        }
    }

    void TriggerGameOver()
    {
        isGameOver = true;
        isMoving = false;
        score.isGameOver = true;
        rb.linearVelocity = Vector2.zero;

        if (redBallSpawner != null)
        {
            redBallSpawner.isSpawningActive = false;
            redBallSpawner.ClearAllRedBalls();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Block" && !isWon && !isGameOver)
        {
            Destroy(collision.gameObject);
            score.playerScore++;

            if (grid.ActiveBlockCount() <= 1)
            {
                isWon = true;
                isMoving = false;
                rb.linearVelocity = Vector2.zero;
                score.isGameWon = true;

                if (redBallSpawner != null)
                {
                    redBallSpawner.isSpawningActive = false;
                    redBallSpawner.ClearAllRedBalls();
                }
            }
        }
    }
}