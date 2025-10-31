using UnityEngine;
using DG.Tweening;
using System.Collections;

public class Enemy : MonoBehaviour
{
    public Rigidbody2D rb;
    public float knockbackForce = 5f;
    public float knockbackDuration = 1f;

    public float rotationSpeed = 5f; // Speed at which the enemy rotates towards the target
    public float speed = 3;
    public GameObject Target;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;

        Target = GameObject.Find("Player");
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        LookAtTarget();
        MoveToTarget();
    }
    public void MoveToTarget()
    {
        Vector2 dirToLook = (Target.transform.position - transform.position).normalized;

        //transform.position += (Vector3)dirToLook * speed * Time.deltaTime ; 

        transform.position = Vector3.MoveTowards(transform.position, Target.transform.position, speed * Time.deltaTime);
       
    }
    public void LookAtTarget()
    {
        Vector2 dirToLook = (Target.transform.position - transform.position).normalized;

        //transform.right = dirToLook;
        transform.right = Vector3.MoveTowards(transform.right, dirToLook, rotationSpeed * Time.deltaTime);
    }
    public void TakeDamage(GameObject Hitter)
    {
        print("Hit: " + Hitter.name); 
        GetComponent<SpriteRenderer>().DOColor(Color.red, 0.5f).OnComplete(() =>
        {
            GetComponent<SpriteRenderer>().DOColor(Color.white, 0.5f);
        });

        print("velocity" + rb.linearVelocity);

        Vector2 knockbackDirection = (transform.position - Hitter.transform.position).normalized;
        rb.AddForce(knockbackDirection * knockbackForce, ForceMode2D.Impulse);
        StartCoroutine(StopKnockback());

        
    }

    public IEnumerator StopKnockback()
    {
        speed = 0; // Stop moving while knocked back

        yield return new WaitForSeconds(knockbackDuration);
        rb.linearVelocity = Vector2.zero;
        speed = 1; // Resume normal speed after knockback duration
    }
}
