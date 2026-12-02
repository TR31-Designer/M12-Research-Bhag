using UnityEngine;

public class Block : MonoBehaviour
{
    [Header("Sweep Settings")]
    public float detectionRadius = 5f;
    public float followSpeed = 12f;
    public float returnSpeed = 6f;

    private Transform ball;

    public void Initialize(Transform ballTransform)
    {
        ball = ballTransform;
    }

    void Update()
    {
        if (ball == null) return;

        Vector2 toBall = (Vector2)ball.position - (Vector2)transform.position;
        float distance = toBall.magnitude;
        float currentZ = NormalizeAngle(transform.eulerAngles.z);

        if (distance <= detectionRadius && distance > 0.001f)
        {
            // Angle of the ball around the block (-180 to +180 deg)
            float angleToBall = Mathf.Atan2(toBall.y, toBall.x) * Mathf.Rad2Deg;

            // Offset by 90 deg so the block passes through vertical (±90 deg) and continues turning
            // as the ball's angle sweeps past the block from any direction
            float sweepAngle = NormalizeAngle(angleToBall + 90f);

            // Fade influence smoothly near the outer edge of detectionRadius
            float weight = 1f - Mathf.Clamp01(distance / detectionRadius);
            float targetZ = Mathf.LerpAngle(0f, sweepAngle, weight);

            float nextZ = Mathf.LerpAngle(currentZ, targetZ, followSpeed * Time.deltaTime);
            transform.rotation = Quaternion.Euler(0f, 0f, nextZ);
        }
        else
        {
            float nextZ = Mathf.LerpAngle(currentZ, 0f, returnSpeed * Time.deltaTime);
            transform.rotation = Quaternion.Euler(0f, 0f, nextZ);
        }
    }

    private float NormalizeAngle(float angle)
    {
        angle %= 360f;
        if (angle > 180f) angle -= 360f;
        return angle;
    }
}