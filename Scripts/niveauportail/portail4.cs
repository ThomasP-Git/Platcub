using UnityEngine;
using UnityEngine.SceneManagement;

public class portail4 : MonoBehaviour
{

    void OnTriggerEnter2D(Collider2D c)
    {
        if (c.CompareTag("Player") && SceneManager.GetActiveScene().name == "niveau4")
        {
            SceneManager.LoadScene("niveau5");
        }
        else if (c.CompareTag("Player") && SceneManager.GetActiveScene().name == "niveau4.1")
        {
            SceneManager.LoadScene("niveau5.1");
        }
    }
}
