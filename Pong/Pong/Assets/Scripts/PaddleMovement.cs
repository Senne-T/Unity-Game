using UnityEngine;

public class PaddleMovement : MonoBehaviour
{
    public Rigidbody2D rb;
    public float speed;
    private float movement;

    // Update is called once per frame
    void Update()
    {
        movement = Input.GetAxis("Vertical");

        rb.linearVelocity = new Vector2(0, movement * speed);
    }
}
