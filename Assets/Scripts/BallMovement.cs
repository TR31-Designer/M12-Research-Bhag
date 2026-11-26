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
        if (collision.gameObject.CompareTag("Block") && !isWon)
        {
            if (collision.collider != null && !collision.collider.enabled)
            {
                return;
            }

            if (collision.collider != null)
            {
                collision.collider.enabled = false;
            }

            GameObject hitBlock = collision.gameObject;
            Destroy(hitBlock);
            score.playerScore++;

            // When the last block is hit, stop the ball and show "You won!"
            if (grid.ActiveBlockCount() <= 1)
            {
                isWon = true;
                isMoving = false;
                rb.linearVelocity = Vector2.zero;
                score.isGameWon = true;
            }
            else
            {
                grid.SwapBlockLocations(hitBlock);
            }
        }
    }
}
