using System;
using System.Collections;
using UnityEngine;



public class knifeScript : MonoBehaviour
{
    public bool lookleft;
    public float moveDirection;
    public GameObject playerTake;
    public GameObject poofTake;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        GameObject player = GameObject.FindGameObjectWithTag("Player");     
        Physics2D.IgnoreCollision(player.GetComponent<Collider2D>(), GetComponent<Collider2D>());
        StartCoroutine(destroySelf(0.4f));
        if (lookleft == false)
        {
            moveDirection = 13;

            
        }
        else
        {
            moveDirection = -13;
            Vector3 ls = transform.localScale;
            ls.x *= -1f;
            transform.localScale = ls;
        }
    
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            Destroy(gameObject);
            Instantiate(poofTake, gameObject.transform.position, Quaternion.identity);
        }

        transform.Translate(Vector2.left * moveDirection * Time.deltaTime);
        }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == 6)
        {
            Destroy(gameObject);
        }
    }

    IEnumerator destroySelf(float numTake)
    {
        
        yield return new WaitForSeconds(numTake);
        Destroy(playerTake);
        playerTake.GetComponent<PlayerMovement>().rb.linearVelocityY = 0;
        playerTake.GetComponent<PlayerMovement>().rb.position = gameObject.transform.position;
        Instantiate(poofTake, gameObject.transform.position, Quaternion.identity);
       // playerTake.transform.position = gameObject.transform.position;
        Destroy(gameObject);
        
    }

    private void OnDestroy()
    {
        Debug.Log("test");

        if (lookleft == true)
        {
            poofTake.GetComponent<poofScript>().lookleft = true;
        }
       // playerTake.GetComponent<PlayerMovement>().rb.linearVelocityY = 0;
       // playerTake.GetComponent<PlayerMovement>().rb.position = gameObject.transform.position;
    }
}
