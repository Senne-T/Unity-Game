using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class DoodlerMovementScript : MonoBehaviour
{
    private CustomInput input;
    private Vector2 moveVector;
    private Rigidbody2D rb;
    private float moveSpeed = 10f;

    public SpriteRenderer doodlerRenderer;
    public Sprite doodlerLeft;
    public Sprite doodlerRight;

    public GameObject propellerPrefab;
    private GameObject activePropeller;
    private Vector3 propellerOffset = new Vector3(0.125f, 0.8f, 0f);

    private bool isFlying = false;
    private float flightTimer = 0f;
    private float propellerForce = 0f;

    private float springForce = 0f;

    private void Awake()
    {
        input = new CustomInput();
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        input.Enable();
        input.Player.Movement.performed += OnMovementPerformed;
        input.Player.Movement.canceled += OnMovementCancelled;
    }

    private void OnDisable()
    {
        input.Disable();
        input.Player.Movement.performed -= OnMovementPerformed;
        input.Player.Movement.canceled -= OnMovementCancelled;
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveVector.x * moveSpeed, rb.linearVelocity.y);

        if (moveVector.x < 0)
        {
            doodlerRenderer.sprite = doodlerLeft;
        }
        else if (moveVector.x > 0)
        {
            doodlerRenderer.sprite = doodlerRight;
        }

        if (isFlying)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, propellerForce);
            flightTimer -= Time.deltaTime;

            if (activePropeller != null)
            {
                activePropeller.transform.position = transform.position + propellerOffset;
            }

            if (flightTimer <= 0f)
            {
                isFlying = false;
                
                if (activePropeller != null)
                {
                    Destroy(activePropeller);
                    activePropeller = null;
                }
            }
        }
    }

    public void ActivatePropeller(float force, float duration)
    {
        propellerForce = force;
        flightTimer = duration;
        isFlying = true;

        if (propellerPrefab != null && activePropeller == null)
        {
            Vector3 offset = new Vector3(0.125f, 0.8f, 0f);
            activePropeller = Instantiate(propellerPrefab, transform.position + offset, Quaternion.identity);
            Animator anim = activePropeller.GetComponent<Animator>();
            if (anim != null)
            {
                anim.Play("propellerAnimation");
            }
        }
    }

    public void ActivateSpring(float Force)
    {
        springForce = Force;

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, springForce);
    }

    private void OnMovementPerformed(InputAction.CallbackContext value)
    {
        moveVector = value.ReadValue<Vector2>();
    }

    private void OnMovementCancelled(InputAction.CallbackContext value)
    {
        moveVector = Vector2.zero;
    }
}
