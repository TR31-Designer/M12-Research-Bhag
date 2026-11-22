using UnityEngine;

public class BallMovement : MonoBehaviour
{
    public Rigidbody2D rb;
    public float speed;
    public Score score;
    public Transform paddle;
    public Grid grid;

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
            // Press Space to start once ready
            if (!isMoving && Input.GetKeyDown(KeyCode.Space))
            {
                StartBallMove();
            }

            // If ball falls past bottom, reset to start position and wait for Space
            if (transform.position.y < -5f)
            {
                RestartGame();
            }
        }
        else
        {
            // Game is won: press Space to reset everything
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
        if (collision.gameObject.tag == "Block" && !isWon)
        {
            Destroy(collision.gameObject);
            score.playerScore++;
            transform.localScale += new Vector3(0.2f, 0.2f, 0f);

            // Check if no blocks are left (accounting for the one just destroyed)
            if (grid.ActiveBlockCount() <= 1)
            {
                isWon = true;
                isMoving = false;
                rb.linearVelocity = Vector2.zero;
                score.isGameWon = true;
            }
        }
    }
}