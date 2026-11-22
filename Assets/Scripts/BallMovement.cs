using UnityEngine;

public class BallMovement : MonoBehaviour
{
    public Rigidbody2D rb;
    public float speed;
    public Score score;
    public Transform paddle;
    public Grid grid;

    public float scaleStep = 0.2f;
    public float minScale = 0.2f;

    private Vector3 initialScale;
    private bool isMoving = false;
    private bool isWon = false;

    void Start()
    {
        initialScale = transform.localScale;
        PrepareBall();
    }

    void PrepareBall()
    {
        isMoving = false;
        isWon = false;
        score.isGameWon = false;

        transform.position = new Vector2(0, -3);
        transform.localScale = initialScale;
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
        if (isWon)
        {
            return;
        }

        if (collision.gameObject.tag == "Block")
        {
            Destroy(collision.gameObject);
            score.playerScore++;

            // Grow on block hit
            transform.localScale += new Vector3(scaleStep, scaleStep, 0f);

            // When the last block is hit, stop the ball and show "You won!"
            if (grid.ActiveBlockCount() <= 1)
            {
                isWon = true;
                isMoving = false;
                rb.linearVelocity = Vector2.zero;
                score.isGameWon = true;
            }
        }
        else if (collision.gameObject.tag == "Wall")
        {
            // Shrink on screen-edge wall hit, clamped above zero
            float newX = Mathf.Max(minScale, transform.localScale.x - scaleStep);
            float newY = Mathf.Max(minScale, transform.localScale.y - scaleStep);
            transform.localScale = new Vector3(newX, newY, transform.localScale.z);
        }
    }
}