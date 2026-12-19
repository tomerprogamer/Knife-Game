using System.Collections;
using NUnit.Framework.Constraints;
using UnityEngine;

public class poofScript : MonoBehaviour
{
    public bool lookleft;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (lookleft == true)
        {
            Vector3 ls = transform.localScale;
            ls.x *= -1f;
            transform.localScale = ls;
        }

        StartCoroutine(destroySelf());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator destroySelf()
    {
        yield return new WaitForSeconds(0.5f);
        Destroy(gameObject);
    }
}
