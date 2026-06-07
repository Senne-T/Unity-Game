using UnityEngine;

public class ComputerPaddleMovement : MonoBehaviour
{
    public Rigidbody2D rb;
    public Rigidbody2D ball;
    public float speed;
    public float reactionTime;

    private Vector2 startPos;
    private float targetY;

    void Start()
    {
        startPos = transform.position;
        targetY = startPos.y;
    }

    void Update()
    {
        float difference = ball.position.y - targetY;

        if (difference != 0)
        {
            targetY += difference * reactionTime;
        }

        float direction = targetY - transform.position.y;

        if (direction > 1f) direction = 1f;
        else if (direction < -1f) direction = -1f;

        rb.linearVelocity = new Vector2(0, direction * speed);
    }
}
