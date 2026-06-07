using UnityEngine;

public class PlatformFloorScript : MonoBehaviour
{

    public Transform target;
    public float offsetY = -1f;

    private void LateUpdate()
    {
        if (target.position.y - offsetY > transform.position.y)
        {
            Vector3 newPosition = new Vector3(transform.position.x, target.position.y - offsetY, transform.position.z);
            transform.position = newPosition;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Platform"))
        {
            Destroy(collision.gameObject);
        }

        if (collision.CompareTag("Propeller"))
        {
            Destroy(collision.gameObject);
        }

        if (collision.CompareTag("Spring"))
        {
            Destroy(collision.gameObject);
        }
    }
}
