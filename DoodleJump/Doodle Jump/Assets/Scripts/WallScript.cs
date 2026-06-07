using System;
using UnityEngine;

public class WallScript : MonoBehaviour
{
    public Transform target;
    public Rigidbody2D leftWallRb;
    public Rigidbody2D rightWallRb;
    public bool isLeftWall;
    public float margin;

    // Volgen van de walls
    private void LateUpdate()
    {
        if (target.position.y > transform.position.y)
        {
            Vector3 newPosition = new Vector3(transform.position.x, target.position.y, transform.position.z);
            transform.position = newPosition;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Doodler")) return;

        Vector3 playerPos = target.position;

        if (isLeftWall)
        {
            playerPos.x = rightWallRb.position.x - margin;
        }
        else
        {
            playerPos.x = leftWallRb.position.x + margin;
        }

        target.position = playerPos;
    }
}
