using UnityEngine;

public class mouvplat2 : MonoBehaviour
{
    public Rigidbody2D body;

    public float speed = 2f;

    public float durée = 2f; 

    private float minuteur;


    public Vector2 direction = Vector2.right;

    void Start()
    {
        minuteur = durée;
    }
   
    void FixedUpdate()
    {
        body.MovePosition(body.position + direction.normalized * speed * Time.fixedDeltaTime);

        durée -= Time.fixedDeltaTime;

        if (durée <= 0f)
        {
            direction = -direction;
           durée = minuteur;
        }
    }
}
