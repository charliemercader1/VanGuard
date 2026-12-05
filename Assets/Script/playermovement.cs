using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class playermovement : MonoBehaviour
{
    public float speed = 10;
    public float jumpForce = 5;
    public float gravitymul = 1;

    public int maxJumps = 2;

    public InputActionReference moveAction;
    public InputActionReference jumpAction;
    Rigidbody rb;
    Animator animator;

    private Vector2 moveInput;

    private int jumpsRemaining;
    private bool isGrounded;
    private bool wasGrounded;
    private bool isFacingRight = true;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        jumpsRemaining = maxJumps;
    }

    private void OnEnable()
    {
        moveAction.action.Enable();
        jumpAction.action.Enable();
    }

    private void OnDisable()
    {
        moveAction.action.Disable();
        jumpAction.action.Disable();
    }

    void Update()
    {
        moveInput = moveAction.action.ReadValue<Vector2>();
        jump();
        handleFlip();
    }

    private void FixedUpdate()
    {
        Vector3 velocity = rb.velocity;
        velocity.x = moveInput.x * speed;
        rb.velocity = velocity;
        animator.SetFloat("velo", Mathf.Abs(rb.velocity.x));
        animator.SetFloat("yvelo", rb.velocity.y);

        rb.AddForce(Physics.gravity * gravitymul, ForceMode.Acceleration);

        if (isGrounded && !wasGrounded)
        {
            animator.SetBool("isJumping", false);
            jumpsRemaining = maxJumps;
        }
        else if (!isGrounded && wasGrounded)
        {
            animator.SetBool("isJumping", true);
        }

        wasGrounded = isGrounded;
        isGrounded = false;
    }

    private void OnCollisionStay(Collision collision)
    {
        foreach (ContactPoint contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                isGrounded = true;
                break;
            }
        }
    }
    void jump()
    {
        if (jumpAction.action.WasPressedThisFrame())
        {
            if (jumpsRemaining > 0)
            {
                jumpsRemaining--;
                Vector3 velocity = rb.velocity;
                velocity.y = 0f;
                rb.velocity = velocity;

                rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
                animator.SetBool("isJumping", true);
            }
        }
    }
    public void handleFlip()
    {
        if (moveInput.x > 0 && !isFacingRight)
        {
            flip();
        }
        else if (moveInput.x < 0 && isFacingRight)
        {
            flip();
        }
    }
    public void flip()
    {
        isFacingRight = !isFacingRight;
        transform.Rotate(0f, 180f, 0f);
    }
}