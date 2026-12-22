using System;
using UnityEngine;
using static UnityEngine.SceneManagement.SceneManager;

public class doorScript : MonoBehaviour
{
    
    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            {
                if (GetActiveScene().buildIndex != 6)
                {
                    LoadScene(GetActiveScene().buildIndex + 1);
                }
                else
                {
                    LoadScene(0);
                }
            }
        }
    }
}
