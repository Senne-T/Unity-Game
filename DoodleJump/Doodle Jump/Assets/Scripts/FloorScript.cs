using UnityEngine;
using UnityEngine.SceneManagement;

public class FloorScript : MonoBehaviour
{
    public Transform target;
    public float offsetY = 10.5f;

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
        if (collision.CompareTag("Doodler"))
        {
            SceneManager.LoadScene(2);
        }
    }
}
