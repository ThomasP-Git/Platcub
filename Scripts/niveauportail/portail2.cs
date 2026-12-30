using UnityEngine;
using UnityEngine.SceneManagement;

public class portail2 : MonoBehaviour
{

    void OnTriggerEnter2D(Collider2D c)
    {
        if (c.CompareTag("Player") && SceneManager.GetActiveScene().name == "niveau2")
        {
            SceneManager.LoadScene("niveau3");
        }
        else if (c.CompareTag("Player") && SceneManager.GetActiveScene().name == "niveau2.1")
        {
            SceneManager.LoadScene("niveau3.1");
        }
    }
}
