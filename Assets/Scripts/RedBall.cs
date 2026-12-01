using UnityEngine;

public class RedBall : MonoBehaviour
{
    public float fallSpeed = 6f;
    public float destroyY = -6f;

    private bool hasHit = false;

    void Update()
    {
        transform.position += Vector3.down * fallSpeed * Time.deltaTime;

        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit)
        {
            return;
        }

        if (other.CompareTag("Player") || other.GetComponent<PlayerMovement>() != null)
        {
            hasHit = true;

            BallMovement ballMovement = FindAnyObjectByType<BallMovement>();
            if (ballMovement != null)
            {
                ballMovement.OnPlayerHitByRedBall();
            }

            // Only destroy this red ball, not other red balls in the scene
            Destroy(gameObject);
        }
    }
}