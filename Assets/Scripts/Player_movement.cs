 using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{

    [SerializeField] float velocity;
    private Vector2 movementInput;
    private Rigidbody2D rb;
     [SerializeField] private Animator animator;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Called by the Player Input component
    public void OnMove(InputValue value)
    {
        if (value !=  null && value.Get<Vector2>() != Vector2.zero) {
            animator.SetBool("isMoveing", true);
        } else {
            animator.SetBool("isMoveing", false);
        }
        movementInput = value.Get<Vector2>();
    }

    void FixedUpdate()
    {
        // We set the velocity directly for responsive, smooth movement
        rb.linearVelocity = movementInput * velocity;
    }
} 