using UnityEngine;
using UnityEngine.SceneManagement;

public class portail3 : MonoBehaviour
{

    void OnTriggerEnter2D(Collider2D c)
    {
        if (c.CompareTag("Player") && SceneManager.GetActiveScene().name == "niveau3")
        {
            SceneManager.LoadScene("niveau4");
        }
        else if (c.CompareTag("Player") && SceneManager.GetActiveScene().name == "niveau3.1")
        {
            SceneManager.LoadScene("niveau4.1");
        }
    }
}
