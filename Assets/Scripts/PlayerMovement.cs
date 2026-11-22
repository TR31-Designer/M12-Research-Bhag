using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed;
    public Rigidbody2D rigidBody;
    public float boundary;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float movementHorizontal = Input.GetAxisRaw("Horizontal");
        rigidBody.linearVelocity= new Vector2(movementHorizontal*speed,0);
        if (transform.position.x > boundary){                                      // keeping it within a boundary
            transform.position= new Vector2(boundary, transform.position.y);
        }
        if (transform.position.x < -boundary){
            transform.position= new Vector2(-boundary, transform.position.y);
        }
        // transform.position+=Vector3.right*movementHorizontal*speed*Time.deltaTime;
    }
}
