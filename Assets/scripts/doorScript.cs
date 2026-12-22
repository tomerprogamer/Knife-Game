using System;
using UnityEngine;
using static UnityEngine.SceneManagement.SceneManager;

public class doorScript : MonoBehaviour
{
    //Code here meant to move the player to next level, will send back to menu if theres no other rooms
    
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
                    Destroy(GameObject.FindWithTag("audio"));
                    LoadScene(0);
                    
                }
            }
        }
    }
}
