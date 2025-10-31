using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;

public enum Direction
{
    Up,
    Down,
    Left,
    Right
}
public class OrcController : MonoBehaviour
{
    public int Health = 10;
    public Direction dir;
    public float RadiusOfAttack = 1.5f;
    public float AngleOfAttack = 120;
    public float BaseSpeed = 2;
    public float speed;
    public Rigidbody2D rb;
    void Start()
    {
        rb.gravityScale = 0f;
        speed = BaseSpeed;
    }
    void Update()
    {
        PerformAttack();
        Movement();
    }
    public void PerformAttack()
    {
        if(Input.GetMouseButtonDown(0))
        {
           Invoke("TriggerAttack", 0.3f); 
        } 
    }
    public void TriggerAttack()
    {
        Collider2D[] objs = Physics2D.OverlapCircleAll(transform.position, RadiusOfAttack);
        DrawVectors.Instance.DrawCircle(transform.position, RadiusOfAttack, Color.red, 0.1f);

        for (int i = 0; i < objs.Length; i++)
        {
            if (objs[i].gameObject.tag != "Enemy") continue;


            Vector3 dirToObj = (objs[i].transform.position - transform.position).normalized;
            float dot = Vector3.Dot(GetDir(dir), dirToObj);
            float rad = Mathf.Acos(dot);
            float degrees = Mathf.Rad2Deg * rad;

            if (degrees < AngleOfAttack)
            {
                Debug.Log("Hit: " + objs[i].name);
                objs[i].GetComponent<Enemy>().TakeDamage(gameObject);

            }
        }
    }
    private Vector3 GetDir(Direction _dir)
    {
        switch (_dir)
        {
            case Direction.Up: return Vector3.up;
            case Direction.Down: return Vector3.down;
            case Direction.Left: return Vector3.left;
            case Direction.Right: return Vector3.right;
        }
        return Vector3.zero;

    }

    public void Movement()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
              speed = BaseSpeed * 2f;
        }
        if (Input.GetKeyUp(KeyCode.LeftShift))
        {
            speed = BaseSpeed;
        }
        if (Input.GetKey(KeyCode.A))
        {
            transform.position += Vector3.left * speed * Time.deltaTime;
            DrawVectors.Instance.Draw( transform.position,transform.position + Vector3.left,Color.red);
            dir = Direction.Left;
        }
        else if (Input.GetKey(KeyCode.D))
        {
            transform.position += Vector3.right * speed * Time.deltaTime;
            DrawVectors.Instance.Draw(transform.position, transform.position + Vector3.right, Color.blue);
            dir = Direction.Right;
        }
        else if(Input.GetKey(KeyCode.W))
        {
            transform.position += Vector3.up * speed * Time.deltaTime;
            DrawVectors.Instance.Draw(transform.position, transform.position + Vector3.up, Color.yellow);
            dir = Direction.Up;
        }
        else if(Input.GetKey(KeyCode.S))
        {
            transform.position += Vector3.down * speed * Time.deltaTime;
            DrawVectors.Instance.Draw(transform.position, transform.position + Vector3.down, Color.magenta);
            dir = Direction.Down;
        }
    }
}
