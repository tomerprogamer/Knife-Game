using UnityEngine;
using UnityEngine.InputSystem.Controls;

public class refreshScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private float spinSpeed = 90f;
    public GameObject playerTake;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, spinSpeed*Time.deltaTime, 0);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            
            Destroy(gameObject);
            playerTake.GetComponent<PlayerMovement>().canThrow = true;
            playerTake.GetComponent<PlayerMovement>().extrajump = true;
        }
    }
}
