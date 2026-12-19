using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class doorScript : MonoBehaviour
{

    void Start()
    {
        
    }
    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            SceneManager.LoadScene (SceneManager.GetActiveScene().buildIndex + 1);
        }
    }
}
