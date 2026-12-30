using UnityEngine;
using UnityEngine.SceneManagement;

public class respawn : MonoBehaviour
{
    public GameObject coeur1;
    public GameObject coeur2;
    public GameObject coeur3;
    public Sprite plein, vide;

    public static int vies = 3; // partagée par tous les scripts, conservée entre les rechargements
    static bool mort = false;
    static int frameInit = -1;
    void Start()
    {
    // une seule fois par chargement de scène (plusieurs scripts respawn)
        if (Time.frameCount != frameInit)
        {
            frameInit = Time.frameCount;
            if (!mort) vies = 3;   // on arrive dans le niveau autrement qu'en mourant
            mort = false;
        }
        MettreAJourCoeurs();
    }

    void OnTriggerEnter2D(Collider2D c)
    {
        if (!c.CompareTag("Player")) return;

        vies--;

        if (vies <= 0)
        {
            vies = 3; // plus de vies : on repart à 3
        }
        mort = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    

    void MettreAJourCoeurs()
    {
        if(coeur1 == null)return;
        coeur1.GetComponent<UnityEngine.UI.Image>().sprite = vies >= 1 ? plein : vide;
        coeur2.GetComponent<UnityEngine.UI.Image>().sprite = vies >= 2 ? plein : vide;
        coeur3.GetComponent<UnityEngine.UI.Image>().sprite = vies >= 3 ? plein : vide;
    }
}