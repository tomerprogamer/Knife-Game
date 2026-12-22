using UnityEngine;

public class enemyScript : MonoBehaviour
{

    
    public float limit;
    public float limitLeft;
    private float limitRight;
    public bool lookingRight;
    private float mooveSpeed; 
    void Start()
    {
        mooveSpeed = Random.Range(2f, 3f);
        limitRight = transform.position.x + limit;
        limitLeft = transform.position.x - limit;
    }

    
    void Update()
    {
        if (lookingRight)
        {
            transform.position = new Vector2(transform.position.x+(mooveSpeed*Time.deltaTime), transform.position.y);
        }
        else
        {
            transform.position = new Vector2(transform.position.x-(mooveSpeed*Time.deltaTime), transform.position.y);
        }
        if (transform.position.x > limitRight)
        {
            lookingRight = false;   
        }
        if (transform.position.x < limitLeft)
        {
            lookingRight = true;
        }
    }
}
