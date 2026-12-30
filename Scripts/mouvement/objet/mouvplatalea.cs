using UnityEngine;

public class mouvplatalea : MonoBehaviour
{
    public Rigidbody2D body;

    public float speed = 2f;

    public float durée; 

    private float minuteur;
    public Vector2 direction;
    public float xMin = -8f, xMax = 8f;
    public float yMin = -4f, yMax = 4f;

    
    
    

    void Start()
    {
        durée = Random.Range(1f,8f);
        minuteur = durée;
        NouvelleDirection();
    }
   
    void FixedUpdate()
    {
        body.MovePosition(body.position + direction.normalized * speed * Time.fixedDeltaTime);

        minuteur -= Time.fixedDeltaTime;

        bool dehors = body.position.x < xMin || body.position.x > xMax
               || body.position.y < yMin || body.position.y > yMax;

        if (minuteur <= 0f || dehors)
        {
            NouvelleDirection();
            durée = Random.Range(1f, 4f);
            minuteur = durée;
        }
    }

    void NouvelleDirection()
    {
      direction = new Vector2(Random.Range(-2f, 2f), Random.Range(-2f, 2f));

        // Si on est au bord, on force la direction vers l'intérieur
        if (body.position.x < xMin) direction.x = Mathf.Abs(direction.x);
        if (body.position.x > xMax) direction.x = -Mathf.Abs(direction.x);
        if (body.position.y < yMin) direction.y = Mathf.Abs(direction.y);
        if (body.position.y > yMax) direction.y = -Mathf.Abs(direction.y);
    }
}
