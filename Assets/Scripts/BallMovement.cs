using UnityEngine; 

public class BallMovement : MonoBehaviour
{
    public Rigidbody2D rb;
    public float speed;
    public Score score;
    public Transform paddle;
    public Grid grid;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartBallMove();
    }
    void StartBallMove(){    //start the ball moving in all directions
    float xMove= 1;
    float yMove= 1;
    Vector2 direction = new Vector2(xMove, yMove) * speed;
    rb.linearVelocity= direction;
    }

    void Update()
    {
        if(transform.position.y<-5)
        {
            RestartGame();
        }
    }
    void RestartGame()
    {
        grid.CreateGrid();
        transform.position= new Vector2(0,-3);
        paddle.transform.position=new Vector2(0,-4);
        score.playerScore=0;
        StartBallMove();
    }
private void OnCollisionEnter2D(Collision2D collision)
{
    if(collision.gameObject.tag == "Block")
    {
        Destroy(collision.gameObject);
        score.playerScore++;
    }
}
}
