 using JetBrains.Annotations;
using System.Collections;
using UnityEngine;



public class EnemyMovement : MonoBehaviour
{
    public int direction = 1;
    public Transform enemy;
    public Rigidbody2D rb;
    public float speed;
    public float pointA;
    public float pointB;
    public LayerMask groundlayer;
    public Transform ground;
    public Transform walls;

    public Transform player;
    float enemySpeed;
    float startingPoint;
    public float chaseRange;

    public bool isChasing;

    Animator animator;

    public SpriteRenderer spriterenderer;

    public float knockback = 5f;
    private bool isKnockedBack;

    enum EnemyState
    {
        Patrol,
        Chase,
        Blocked
    }

    EnemyState currentState = EnemyState.Patrol;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>(true);
    }

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        startingPoint = enemy.position.x;
        pointA = startingPoint + 8f;
        pointB = startingPoint - 8f;

    }


    private void FixedUpdate()
    {

        enemySpeed = speed * direction;


        if (EnemyState.Blocked == currentState)
        {
            enemySpeed = 0;
        }

        if(isKnockedBack) 
        {
            animator.SetFloat("xVelocity", 0);
            return;
        }
        rb.linearVelocity = new Vector2(enemySpeed, rb.linearVelocity.y);
        animator.SetFloat("xVelocity", Mathf.Abs(enemySpeed));

        if (direction > 0)
        {
            spriterenderer.flipX = true;
        }
        else if (direction < 0)
        {
            spriterenderer.flipX = false;
        }

      
      


    }

    // Update is called once per frame
    void Update()
    {
        if(isKnockedBack)
        {
           
            return;
        }
        Collider2D pAttacked = Physics2D.OverlapCircle(enemy.position, chaseRange, LayerMask.GetMask("Player"));



        if (pAttacked != null)
        {
       
            if (isWall() == false  && isGrounded() == true)
            {
                currentState = EnemyState.Chase;
            }
            else
            {
                currentState = EnemyState.Blocked;
            }
        } else
        {
            currentState = EnemyState.Patrol;
        }




        switch (currentState)
        {
            case EnemyState.Patrol:
                Patrol();

                isChasing = false;
                if (isGrounded() == false || isWall() == true)
                {
                    TurnAround();
                }
                break;
            case EnemyState.Chase:
                ChasePlayer();
                isChasing = true;
                break;
        }





    }

    public void ApplyKnockBack(float knockbackdirection) 
    {
        isKnockedBack = true;

        rb.linearVelocity = new Vector2(knockbackdirection * knockback, rb.linearVelocity.y);
        StartCoroutine(KnockbackRecovery());    
    }

    IEnumerator KnockbackRecovery()
    {
        yield return new WaitForSeconds(0.3f);

        isKnockedBack = false;
    }
    void ChasePlayer()
    {
        Collider2D pAttacked = Physics2D.OverlapCircle(enemy.position, chaseRange, LayerMask.GetMask("Player"));

        if (player.position.x < enemy.position.x)
        {
            direction = -1; 

        }
        else if (player.position.x > enemy.position.x)
        {
            direction = 1;

        }

    }
    public bool isGrounded()
    {
        RaycastHit2D grounded = Physics2D.Raycast(ground.position, Vector2.down, .2f, groundlayer);

        // If the raycast hits a collider, the player is grounded and the function returns true. Otherwise, it returns false.
        if (grounded.collider != null)
        {
            return true;
        }
        else
        {
            return false;
        }

    }
    void Patrol()
    {
        
        if (enemy.position.x >= pointA)
        {
            direction = -1;

        }
        else if (enemy.position.x <= pointB)
        {
            direction = 1;

        }
    }

    void TurnAround()
    {
        direction *= -1;
        Vector3 groundPosition = ground.localPosition;  // get
        groundPosition.x *= -1;                         // modify
        ground.localPosition = groundPosition;
    }

    public bool isWall()
    {
        RaycastHit2D wall = Physics2D.Raycast(walls.position, Vector2.right * direction, .2f, groundlayer);

        if (wall.collider != null)
        {
            Debug.Log("Wall Detected");
            return true;

        }
        else
        {
            return false;
        }
    }


}
