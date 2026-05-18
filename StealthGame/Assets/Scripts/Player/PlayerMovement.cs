using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    Rigidbody2D rb;
    Vector2 moveInput;

    [SerializeField] float baseSpeed = 5f;
    [SerializeField] float dashSpeed = 15f;
    [SerializeField] float dashDuration = 0.2f;
    [SerializeField] float dashCooldown = 1f;

    float currentSpeed;
    float dashTimer;
    float cooldownTimer;
    bool isDashing;
    float sprintSpeed;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprintSpeed = baseSpeed * 2;
    }

    // Update is called once per frame
    void Update()
    {
        if (cooldownTimer > 0)
        {
            cooldownTimer -= Time.deltaTime;
        }

        if (Input.GetKey(KeyCode.LeftShift))
        {
            currentSpeed = sprintSpeed;
        }
        else
        {
            currentSpeed = baseSpeed;
        }
        rb.linearVelocity = moveInput * currentSpeed;

        if (Input.GetKeyDown(KeyCode.Q) && !isDashing && cooldownTimer <= 0)
        {
            isDashing = true;
            dashTimer = dashDuration;
            cooldownTimer = dashCooldown;
        }

        if (isDashing)
        {
            dashTimer -= Time.deltaTime;
            rb.linearVelocity = moveInput.normalized * dashSpeed;

            if (dashTimer <= 0f)
            {
                isDashing = false;
            }

            return;
        }

    }

    private void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }
}
