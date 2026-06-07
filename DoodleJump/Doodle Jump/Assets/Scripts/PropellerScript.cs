using UnityEngine;

public class PropellerScript : MonoBehaviour
{
    public float flightForce = 15f;
    public float flightDuration = 2.5f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Doodler"))
        {
            DoodlerMovementScript doodler = collision.GetComponent<DoodlerMovementScript>();
            if (doodler != null)
            {
                doodler.ActivatePropeller(flightForce, flightDuration);
                Destroy(gameObject);
            }
        }
    }
}
