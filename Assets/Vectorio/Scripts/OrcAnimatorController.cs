using UnityEngine;

public class OrcAnimatorController : MonoBehaviour
{
    Animator animator;
    private float animationSpeed = 0.5f;


    private Vector2 input;
    private Vector2 lastDirection = Vector2.down; 
    private string activeAxis = ""; 
    bool isMoving;
    bool isRunning;
    bool isAttacking;

    bool CanMove = true;
    void Start()
    {
        animator = GetComponent<Animator>();
        animator.speed = animationSpeed;
      
    }

    void Update()
    {
        if(Input.GetMouseButtonDown(0) && !isAttacking)
        {
            animator.SetTrigger("Attack");
            isAttacking = true;
            Invoke("EnableAttack", 1f); // Re-enable attack after 0.5 seconds

        }
        if(!CanMove)
        {
            isMoving = false;
            isRunning = false;
            Animate();
            return;
        }
        isMoving = input != Vector2.zero;
        isRunning = Input.GetKey(KeyCode.LeftShift);

        animator.SetFloat("Horizontal", Mathf.Round(input.x));
        animator.SetFloat("Vertical", Mathf.Round(input.y));
        HandleInput();
        Animate();

    }
    private void HandleInput()
    {
        if (activeAxis == "")
        {
            if (Input.GetAxisRaw("Vertical") != 0)
                activeAxis = "Vertical";
            else if (Input.GetAxisRaw("Horizontal") != 0)
                activeAxis = "Horizontal";
        }
        if (activeAxis == "Vertical")
        {
            float v = Input.GetAxisRaw("Vertical");
            input = new Vector2(0, v);

            if (v == 0)
            {
                input = Vector2.zero;
                activeAxis = "";
            }
        }
        else if (activeAxis == "Horizontal")
        {
            float h = Input.GetAxisRaw("Horizontal");
            input = new Vector2(h, 0);

            if (h == 0)
            {
                input = Vector2.zero;
                activeAxis = "";
            }
        }
        else
        {
            input = Vector2.zero;
        }
        if (input != Vector2.zero)
        {
            lastDirection = input;
        }
    }
    private void Animate()
    {
        animator.SetFloat("Horizontal", input.x);
        animator.SetFloat("Vertical", input.y);
        animator.SetFloat("LastHorizontal", lastDirection.x);
        animator.SetFloat("LastVertical", lastDirection.y);

        animator.SetBool("IsMoving", isMoving);
        animator.SetBool("IsRunning", isRunning);
    }
    public void DisableMovement()
    {
        CanMove = false;
    }

    public void EnableMovement()
    {
        CanMove = true;
    }
    public void EnableAttack()
    {
        isAttacking = false;
    }
}
