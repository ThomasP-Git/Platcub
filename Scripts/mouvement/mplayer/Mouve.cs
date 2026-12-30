using System.Threading;
using UnityEngine;

public class Mouve : MonoBehaviour
{
    public Rigidbody2D body;
    private float speed = 10f;
    private float move;
    private bool ausol;
    public KeyCode jumpKey = KeyCode.Space;
    private float jump = 15f;

    Animator anim;
    SpriteRenderer sr;

    void Start()
    {
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }
    
    // Update is called once per frame
    void Update()
    {   
       move = Input.GetAxis("Horizontal");

       body.linearVelocity = new Vector2 (move * speed, body.linearVelocity.y);

       if (Input.GetKeyDown(jumpKey) && ausol)
        {
            body.linearVelocity = new Vector2 (move * speed, jump);
            anim.SetTrigger("ground");
        }
        anim.SetBool("run", Mathf.Abs(move) > 0.1f);
        
        if (move > 0.1f)
        {
            sr.flipX = false;
        }    
        else if (move < -0.1f)
        {
            sr.flipX = true;
        }
    }

   void OnCollisionStay2D(Collision2D c)
    {
       if (c.gameObject.CompareTag("Sol")) // tag
       { 
        foreach (var contact in c.contacts)
        {
         if (contact.normal.y > 0.5f) // dire que c'est un sol
            {
                ausol = true; // met sol a true
            }
        }
       } 
    }


    void OnCollisionExit2D(Collision2D c)
    {
         if (c.gameObject.CompareTag("Sol")) ausol = false; // met sol a false
    }
}   

