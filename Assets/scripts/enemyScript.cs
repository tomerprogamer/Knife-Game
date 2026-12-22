using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class enemyScript : MonoBehaviour
{

    
    public float limit;
    public float limitLeft;
    private float limitRight;
    public bool lookingRight;
    private float mooveSpeed; 
    private SpriteRenderer spriteRenderer;

    private Rigidbody2D body; 
    private SpriteRenderer  sprite;
    
    void Start()
    {
        body = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        mooveSpeed = Random.Range(2f, 3f);
        limitRight = transform.position.x + limit;
        limitLeft = transform.position.x - limit;
        changeDirection(1);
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
            changeDirection(1);
        }
        if (transform.position.x < limitLeft)
        {
            lookingRight = true;
            changeDirection(-1);
        }
    }

    private void FixedUpdate()
    {
        body.linearVelocity = new Vector2(mooveSpeed, body.linearVelocity.y);
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "dagger")
        {
            Destroy(gameObject);
        }
    }

    void changeDirection(int numtake)
    {
        var scale = transform.localScale;
        scale.x = numtake;
        transform.localScale = scale;
    }
}
