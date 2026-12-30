using UnityEngine;

public class cparametre : MonoBehaviour
{

    public GameObject parametre;
    public GameObject menu;
    public GameObject exitth;

    public GameObject menuchoixniv;


    void Start()
    {
        if (choixni.canvasAActiver == "niveau1")
        {
            menu.SetActive(false);
            menuchoixniv.SetActive(true);
        }
        else
        {
            menu.SetActive(true);
            menuchoixniv.SetActive(false);
        }

        choixni.canvasAActiver = "";
    }


    public void Ouvrir()
    {
        parametre.SetActive(true);
        menu.SetActive(false);
    }

    public void Fermer()
    {
        parametre.SetActive(false);
        menu.SetActive(true);
    }

    public void Exit()
    {
        parametre.SetActive(false);
        menu.SetActive(false);
        exitth.SetActive(true);
    }

}
