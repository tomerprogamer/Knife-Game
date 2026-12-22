using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    //many variables here as this is the bulk of the game (focused on player), amongst them are mostly things that make the movement possible and allow extra features such as coyotee timing.
    float horizontalInput;
    public AudioSource audioSource;
    public AudioClip deathSound;
    private float moveSpeed = 5f; 
    public GameObject knife;
    private GameObject activeKnife;
    bool isfacingRight = false;
    private bool canReset = false;
    bool faceLeft = true;
    public bool canThrow = true;
    float coyoteeTime = 0.1f;
    public bool extrajump = false;
    float coyoteeTimer;
    float jumpForce = 5.5f;
    [SerializeField] private Animator animator;
    bool isJump = false;
    public Vector2 boxSize;  
    public float castDistance;
    public LayerMask groundLayer;
    public LayerMask deathLayer;
    public Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
    }
    public bool isGrounded() //Used to check if the player touches ground and will be used for both the throw check and the jump check 
    {
        if (Physics2D.BoxCast(transform.position, boxSize, 0, -transform.up, castDistance, groundLayer))
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        //Knife throwing code 
        
        if (Input.GetKeyDown(KeyCode.E)||Input.GetMouseButtonDown(0)) //main code for the knife throw, uses functions to make it work 
        {
            
            if (activeKnife ==null&&canThrow)
            {
                canThrow = false; //prevent players from spamming knife 
                animator.SetBool("isThrow", true); //starts animation 
                StartCoroutine(throwKnife());
                StartCoroutine(AnimationEnd());
                StartCoroutine(WaitThrow(1f));
                canReset = false;
            }
            else
            {
                //rb.linearVelocityY = 0;
           //     if (activeKnife !=null)
          //  {
              //  rb.position = activeKnife.transform.position;
               // Destroy(gameObject);
          //  }
        }
        }
        //Movement code
        
        if (!animator.GetBool("isThrow"))
        {
            horizontalInput = Input.GetAxis("Horizontal");

            if (horizontalInput < 0f)
            {
                faceLeft = true;
            }

            if (horizontalInput > 0f)
            {
                faceLeft = false;
            }



            if (Input.GetButtonDown("Jump") && (coyoteeTimer>0f||extrajump)) //This part is responsible for the coyotee jump by reseting the time when hitting ground 
            {
                animator.SetBool("isJump", true);
                extrajump = false;
                coyoteeTimer = 0f;
                rb.linearVelocity = new Vector2(0f, jumpForce);
                isJump = true;

            }

            FlipSprite();
        }
        else
        {
            horizontalInput = 0;
        }
        if (horizontalInput != 0 && !isJump)
        {
            animator.SetBool("isRun", true);
        }
        else
        {
            animator.SetBool("isRun", false);
        }

        if (isGrounded() && rb.linearVelocity.y <= 0.01f)
        {
            animator.SetBool("isJump", false);
            isJump = false;
        }

        if (isGrounded())
        {
            extrajump = false;
            coyoteeTimer = coyoteeTime;
            if (canReset)
            {
                canThrow = true;
            }
        }
        else
        {
            coyoteeTimer -= Time.deltaTime;
        }
    }

    private void FixedUpdate()
    {
         rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y); //moves the player horizontaly 
    }
    
    void FlipSprite()
    {
        if (isfacingRight && horizontalInput < 0f || !isfacingRight && horizontalInput > 0f) //this flips the player sprite 
        {
            isfacingRight = !isfacingRight;
            Vector3 ls = transform.localScale;
            ls.x *= -1f;
            transform.localScale = ls;
        }
    }


    private void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position-transform.up*castDistance, boxSize); //This takes care of the reycasting 
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == 7) //This part kills the player if they interact with layer 7 
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            GameObject.FindWithTag("audio").GetComponent<audioScript>().playAudio(deathSound);
        }
    }

    IEnumerator throwKnife() //Function responsible of creating the knife itself 
    {
        
        yield return new WaitForSeconds(0.3f);
        
        activeKnife = Instantiate(knife, new Vector3(transform.position.x,transform.position.y-0.2f,0f), transform.rotation); //will instantiate the knife on the player position with some adjustments 
        activeKnife.GetComponent<knifeScript>().playerTake = gameObject; //Takes the object created set active knife to it 
        if (!faceLeft) //makes sure the knife is faacing the direction of the player 
        {
            activeKnife.GetComponent<knifeScript>().lookleft = true;
            

        }
        else
        {
            activeKnife.GetComponent<knifeScript>().lookleft = false;
        }
        StartCoroutine(AnimationEnd()); 
    }

    IEnumerator AnimationEnd() //ends the animation for the throw 
    {
        yield return new WaitForSeconds(0.5f);
        animator.SetBool("isThrow", false);
    }
    IEnumerator WaitThrow(float time) //resets throw time 
    {

        yield return new WaitForSeconds(time);
        canReset = true;
    }

}
