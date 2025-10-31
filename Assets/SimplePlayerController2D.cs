using System;
using System.Collections;
using UnityEngine;

public class SimplePlayerController2D : MonoBehaviour
{
    public Transform groundCheck; 

    public float jumpforce = 4;

    public bool isGrounded = false; 
    private Rigidbody2D rb;

    public bool Inverted = false; 

    public LayerMask groundLayer; 

    private float nextToggleTime = 0f;


    public float jumpGravity = 0.8f;
    public float fallGravity = 3f;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
        rb.gravityScale = 1f; 
    }
    void Update()
    {
        PlayerMovement();
        Jump();
        InverseGravity();
    }
    public void InverseGravity()
    {
        if (Input.GetKeyDown(KeyCode.Q) && Time.time > nextToggleTime)
        {
            Inverted = !Inverted; 
            nextToggleTime = Time.time + 2f;
            if (!Inverted)
            {
                rb.gravityScale = 1f;
                jumpGravity = -jumpGravity;
                fallGravity = -fallGravity;
                transform.rotation = Quaternion.Euler(0, 0, 0);
            }
            else
            {
                rb.gravityScale = -1f;
                jumpGravity = -jumpGravity;
                fallGravity = -fallGravity;
                transform.rotation = Quaternion.Euler(0, 0, 180); 
            }
        }

        
    }
    public void Jump()
    {
        DrawVectors.Instance.DrawCircle(groundCheck.position, 0.1f, Color.red, 0.1f);
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.1f, groundLayer) ;

        print("gravity" + rb.gravityScale);
        if (!isGrounded)
        {
            if (Inverted)
            {
                if (rb.linearVelocityY < 0)
                    rb.gravityScale = jumpGravity;
                else
                    rb.gravityScale = fallGravity;
            }
            else
            {
                if (rb.linearVelocityY > 0)
                    rb.gravityScale = jumpGravity;
                else
                    rb.gravityScale = fallGravity;
            }
               
            
        }

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(transform.up * jumpforce, ForceMode2D.Impulse);
        }
    }
    public void PlayerMovement()
    {
        float moveInput = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * 5, rb.linearVelocity.y); // Adjust the speed as needed
    }
    


}
