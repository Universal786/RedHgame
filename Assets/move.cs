using System.Runtime.CompilerServices;
using UnityEngine;

public class move : MonoBehaviour
{
    //public ParticleSystem ps;
    private Rigidbody2D rb;
    public bool alivecheck = true;
    private SpriteRenderer sr;
    public float dashcooldown = 3;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        //ps = GetComponent<ParticleSystem>();
    }
    void Vel()
    {
        rb.linearVelocity = new Vector2(3, 4);
    }
    void Dash()
    {
        rb.position += new Vector2(4 * Mathf.Cos(rb.rotation * Mathf.Deg2Rad), 4 * Mathf.Sin(rb.rotation * Mathf.Deg2Rad));
        //ps.Play();
    }
    void Strafeleft()
    {
        rb.MoveRotation(rb.rotation + 15);
    }
    void Straferight()
    {
        rb.MoveRotation(rb.rotation - 15);
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        sr.color = new Color(1f, 1f, 1f, 0.2f);
        rb.bodyType = RigidbodyType2D.Static;
        alivecheck = false;
    }
    void FixedUpdate()
    {
        if (alivecheck == true && Pausemanager.pausecheck == false)
        {
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
            {
                this.Vel();
            }
            if (dashcooldown < 3 && dashcooldown >= 0)
            {
                dashcooldown += 0.02f;
            }
            if (dashcooldown >= 3 && (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)))
            {
                this.Dash();
                dashcooldown = 0;
                //ps.Stop();
            }
        }
    }
    void Update()
    {
        if (alivecheck == true && Pausemanager.pausecheck == false)
        {
            rb.bodyType = RigidbodyType2D.Dynamic;
            sr.color = new Color(1f,1f,1f,1f);
            if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
            {
                this.Strafeleft();
            }
            if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
            {
                this.Straferight();
            }
            if (dashcooldown > 3)
            {
                dashcooldown = 3;
            }
        }
        else if(Pausemanager.pausecheck == true)
        {
            rb.bodyType = RigidbodyType2D.Static;
            sr.color = new Color(1f,1f,1f,0.1f);
        }
    }
}