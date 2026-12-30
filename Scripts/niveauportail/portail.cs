using UnityEngine;
using UnityEngine.SceneManagement;


public class portail : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D c)
    {
        if (c.CompareTag("Player") && SceneManager.GetActiveScene().name == "niveau1")
        {
            SceneManager.LoadScene("niveau2");
        }
        else if (c.CompareTag("Player") && SceneManager.GetActiveScene().name == "niveau1.1")
        {
            SceneManager.LoadScene("niveau2.1");
        }
    }
}

