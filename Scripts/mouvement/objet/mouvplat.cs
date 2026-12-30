    using UnityEngine;

public class mouvplat : MonoBehaviour
{
    public Rigidbody2D body;
    private float speed = 3f;

    public Transform A;
    public Transform B;

    private Transform cible;

    void Start()
    {
        body.position = A.position;
        cible = B;
    }

   void FixedUpdate()
    {
        Vector2 nouvellePos = Vector2.MoveTowards(body.position, cible.position, speed * Time.fixedDeltaTime);
        body.MovePosition(nouvellePos);

        if (Vector2.Distance(body.position, cible.position) < 0.05f)
        {
            cible = (cible == A) ? B : A;
        }
    }
}
