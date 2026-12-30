using UnityEngine;

public class menuchoixni : MonoBehaviour
{
    public GameObject menuchoixniv;
    public GameObject menu;

    public void Ouvrir()
    {
        menuchoixniv.SetActive(true);
        menu.SetActive(false);
    } 

    public void Fermer()
    {
        menuchoixniv.SetActive(false);
        menu.SetActive(true);
    }

}

    