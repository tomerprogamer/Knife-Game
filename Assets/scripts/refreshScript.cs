using UnityEngine;
using UnityEngine.InputSystem.Controls;

public class refreshScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private float spinSpeed = 90f;
    public GameObject playerTake;
    void Start()
    {
    //    GameObject player = GameObject.FindGameObjectWithTag("Player");     
      //  Physics2D.IgnoreCollision(player.GetComponent<Collider2D>(), GetComponent<Collider2D>());
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, spinSpeed*Time.deltaTime, 0);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Player")
        {
            
            Destroy(gameObject); //destroys it self and resets player abilities 
            playerTake.GetComponent<PlayerMovement>().canThrow = true;
            playerTake.GetComponent<PlayerMovement>().extrajump = true;
        }

    }
}
