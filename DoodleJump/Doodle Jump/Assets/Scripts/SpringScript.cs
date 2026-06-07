using UnityEngine;

public class SpringScript : MonoBehaviour
{
    public float springForce = 20f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Doodler"))
        {
            DoodlerMovementScript doodler = collision.GetComponent<DoodlerMovementScript>();
            if (doodler != null)
            {
                doodler.ActivateSpring(springForce);
                Destroy(gameObject);
            }
        }
    }
}
