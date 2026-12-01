using UnityEngine;

public class BallMovement : MonoBehaviour
{
    public Rigidbody2D rb;
    public float speed;
    public Score score;
    public Transform paddle;
    public BlockGrid grid;

    private bool isMoving = false;
    private bool isWon = false;

    void Start()
    {
        PrepareBall();
    }

    void PrepareBall()
    {
        isMoving = false;
        isWon = false;
        score.isGameWon = false;

        transform.position = new Vector2(0, -3);
        paddle.position = new Vector2(0, -4);
        rb.linearVelocity = Vector2.zero;
    }

    void StartBallMove()
    {
        isMoving = true;
        float xMove = 1f;
        float yMove = 1f;
        Vector2 direction = new Vector2(xMove, yMove).normalized * speed;
        rb.linearVelocity = direction;
    }

    void Update()
    {
        if (!isWon)
        {
            // Press Space to launch the ball
            if (!isMoving && Input.GetKeyDown(KeyCode.Space))
            {
                StartBallMove();
            }

            // Reset if the ball falls below the bottom
            if (transform.position.y < -5f)
            {
                RestartGame();
            }
        }
        else
        {
            // Press Space after winning to reset the game
            if (Input.GetKeyDown(KeyCode.Space))
            {
                RestartGame();
            }
        }
    }

    void RestartGame()
    {
        score.playerScore = 0;
        grid.CreateGrid();
        PrepareBall();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isWon) return;

        if (collision.transform == paddle || collision.gameObject.CompareTag("Player"))
        {
            grid.SpawnBlockAtRandomFreeSlot();
        }
        else if (collision.gameObject.CompareTag("Block"))
        {
            collision.gameObject.SetActive(false);
            Destroy(collision.gameObject);
            score.playerScore++;

            // Win once playerScore reaches winScore
            if (score.playerScore >= score.winScore)
            {
                isWon = true;
                isMoving = false;
                rb.linearVelocity = Vector2.zero;
                score.isGameWon = true;
            }
            else if (grid.ActiveBlockCount() == 0)
            {
                // Keep playing if all current blocks are cleared before reaching winScore
                grid.SpawnBlockAtRandomFreeSlot();
            }
        }
    }
}