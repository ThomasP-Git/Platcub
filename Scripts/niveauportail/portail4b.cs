using UnityEngine;

public class portail4b : MonoBehaviour
{
    public Transform destination;
    private static bool teleporte = true;

    private void OnTriggerEnter2D(Collider2D joueur)
    {
        if (joueur.CompareTag("Player"))
        {
            if (!teleporte) return;
            joueur.transform.position = destination.position;
            teleporte = false;
            Invoke(nameof(reteleporte), 2f);
        }
    }

    private void reteleporte()
    {
        teleporte = true;
    }
}
