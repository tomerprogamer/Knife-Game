using System;
using System.Collections;
using NUnit.Framework.Constraints;
using UnityEngine;

public class poofScript : MonoBehaviour
{
    public bool lookleft = false;
    public GameObject poofObject; 
    public AudioClip audioClip;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (lookleft == true)
        {
              Vector3 ls = transform.localScale;
            ls.x *= -1f;
            transform.localScale = ls;
        }
       StartCoroutine(makePlayer());
        StartCoroutine(destroySelf());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator destroySelf()
    {
        yield return new WaitForSeconds(0.5f);
        //Instantiate(poofObject, transform.position, transform.rotation);

        Destroy(gameObject);
    }

    IEnumerator makePlayer() //this function moves the player position and play the sfx 
    {
        yield return new WaitForSeconds(0.3f);
        GameObject.FindWithTag("audio").GetComponent<audioScript>().playAudio(audioClip);
        poofObject.GetComponent<PlayerMovement>().rb.linearVelocityY = 0;
        poofObject.GetComponent<PlayerMovement>().rb.position = gameObject.transform.position;

    }

}
