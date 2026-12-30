using UnityEngine;
using UnityEngine.SceneManagement;
public class choixni : MonoBehaviour
{
    public static string canvasAActiver = "";

    public void Ouvrir1()
    {
        SceneManager.LoadScene("niveau1");
    }

    public void Ouvrir1_1()
    {
        SceneManager.LoadScene("niveau1.1");
    }

    public void Fermer()
    {
        canvasAActiver = "niveau1";
        SceneManager.LoadScene("menu");
    }
}
