using UnityEngine;
using UnityEngine.SceneManagement;


public class portail11 : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D c)
    {
        if (c.CompareTag("Player") && SceneManager.GetActiveScene().name == "menu fin")
        {
            SceneManager.LoadScene("niveau1.1");
        }
        else if (c.CompareTag("Player") && SceneManager.GetActiveScene().name == "menu fin.1")
        {
            SceneManager.LoadScene("niveau1.2");
        }
    }
}

