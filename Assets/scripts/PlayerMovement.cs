using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    float horizontalInput;
    private float moveSpeed = 5f;
    public GameObject knife;
    private GameObject activeKnife;
    bool isfacingRight = false; 
    bool faceLeft = true;
    float jumpForce = 6f;
    [SerializeField] private Animator animator;
    bool isJump = false;
    public Vector2 boxSize;  
    public float castDistance;
    public LayerMask groundLayer;
    public LayerMask deathLayer;
    Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    public bool isGrounded()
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
        
        horizontalInput = Input.GetAxis("Horizontal");
        if (horizontalInput < 0f)
        {
            faceLeft = true;
        }
        if (horizontalInput > 0f)
        {
            faceLeft = false;
        }
        
        if (Input.GetKeyDown(KeyCode.E) )
        {
            if (activeKnife ==null)
            {
                throwKnife();
                if (!faceLeft)
                {
                    activeKnife.GetComponent<knifeScript>().lookleft = true;

                }
                else
                {
                    activeKnife.GetComponent<knifeScript>().lookleft = false;
                }
            }
            else
            {
                gameObject.transform.position = activeKnife.transform.position;
            }
        }

        if (horizontalInput  != 0 && isJump == false)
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
        if (Input.GetButtonDown("Jump") && isGrounded())
        {
            animator.SetBool("isJump", true);
            rb.linearVelocity = new Vector2(0f, jumpForce);
            isJump = true;
            
        }
        FlipSprite();
    }

    private void FixedUpdate()
    {
         rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);
    }
    
    void FlipSprite()
    {
        if (isfacingRight && horizontalInput < 0f || !isfacingRight && horizontalInput > 0f)
        {
            isfacingRight = !isfacingRight;
            Vector3 ls = transform.localScale;
            ls.x *= -1f;
            transform.localScale = ls;
        }
    }


    private void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position-transform.up*castDistance, boxSize);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == 7)
        {
            SceneManager.LoadScene("SampleScene");
        }
    }

    public void throwKnife()
    {
        activeKnife = Instantiate(knife, new Vector3(transform.position.x,transform.position.y-0.2f,0f), transform.rotation);
        
    }
}
