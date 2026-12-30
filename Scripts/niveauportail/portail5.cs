using UnityEngine;
using UnityEngine.SceneManagement;
public class portail5 : MonoBehaviour
{

    void OnTriggerEnter2D(Collider2D c)
    {
        if (c.CompareTag("Player") && SceneManager.GetActiveScene().name == "niveau5")
        {
            SceneManager.LoadScene("menu fin");
        }
        else if (c.CompareTag("Player") && SceneManager.GetActiveScene().name == "niveau5.1")
        {
            SceneManager.LoadScene("menu fin.1");
        }
    }
}
