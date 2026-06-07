using System.Collections;
using UnityEngine;

public class BallMovement : MonoBehaviour
{
    public Rigidbody2D rb;
    public float speed;
    public float speedIncrease;

    private Vector2 startPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = transform.position;

        Launch();
    }

    private void Launch()
    {
        float x = Random.Range(0f, 1f) < 0.5f ? -1f : 1f;
        float y = Random.Range(0f, 1f) < 0.5f ? -1f : 1f;

        rb.linearVelocity = new Vector2(x * speed, y * speed);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            IncreaseBallSpeed();
        }
    }

    void IncreaseBallSpeed()
    {
        float currentSpeed = rb.linearVelocity.magnitude;

        rb.linearVelocity = rb.linearVelocity.normalized * (currentSpeed + speedIncrease);
    }

    public void Reset()
    {
        transform.position = startPos;
        rb.linearVelocity = Vector2.zero;

        StartCoroutine(DelayedLaunch());
    }

    private IEnumerator DelayedLaunch()
    {
        yield return new WaitForSeconds(3);
        Launch();
    }
}
