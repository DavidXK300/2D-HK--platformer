using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Animations;
using System.Collections;
using UnityEngine.SceneManagement;

public class Player2 : MonoBehaviour
{
    public HealthUI healthui;
    public Rigidbody2D rb;
    public float speed;
    public Vector2 moveInput;
    public float jumpForce;
    public LayerMask groundlayer;
    public Transform ground;
    public bool isJumping;
    public float lowJumpMultiplier;
    public float fallMultiplier;
    PlayerInput playerInput;

    public int health;

    public bool isInvincible;

    private Vector2 respawnpoint;
    public bool isDead;

    public SpriteRenderer spriterenderer;
    public SpriteRenderer spriteRenderer;

    Animator animator;

    private bool isKnockedBack;

    public bool canAttack = true;


    private void Awake()
    {

        animator = GetComponentInChildren<Animator>(true);
        spriteRenderer = GetComponentInChildren<SpriteRenderer>(true);
    }
    private void Start()
    {
        playerInput = GetComponent<PlayerInput>();
        healthui.UpdateHealth(health);



    }
    void FixedUpdate()
    {
        if (isKnockedBack)
        {
            return;
        }
        // Defines the target speed based on the move input and speed variable
        float targetSpeed = moveInput.x * speed;
                
        if (moveInput.x > 0)
        {
            spriterenderer.flipX = false;
        }
        else if (moveInput.x < 0)
        {
            spriterenderer.flipX = true;
        }

        // Sets the Rigidbody2D's linear velocity to the target speed while preserving the current vertical velocity
        rb.linearVelocity = new Vector2(targetSpeed, rb.linearVelocity.y);
        animator.SetFloat("xVelocity", Mathf.Abs(targetSpeed));
        animator.SetFloat("yVelocity", rb.linearVelocity.y);

    }



    public void OnMove(InputValue value)
    {
        // Gets the move input from the InputValue and assigns it to the moveInput variable
        moveInput = value.Get<Vector2>();
    }

    public void OnJump(InputValue value)
    {

        // Checks if the jump button is pressed and the player is grounded
        if (value.isPressed && isGrounded())
        {
            // Sets the Rigidbody2D's linear velocity to the jump force while preserving the current horizontal velocity
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isJumping = true;


        }
        if (!value.isPressed)
        {
            isJumping = false;
        }
    }

    public void Update()
    // Applies additional gravity to the player when jumping or falling to create a more responsive jump feel
    {

        if (isKnockedBack)
        {
            return;
        }

        if (isJumping == false && rb.linearVelocity.y > 0) {
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (lowJumpMultiplier - 1) * Time.deltaTime;
        }
        if (rb.linearVelocity.y < 0)
        {
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.deltaTime;
        }
        animator.SetBool("isJumping", !isGrounded());
    }


    // Checks if the player is grounded by casting a ray downwards from the ground position and checking for collisions with the ground layer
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


    public void TakeDamage(int damage, Transform attacker)
    {
        if (isInvincible)
        {
            return;
        }
        float knockbackDirection =
    transform.position.x > attacker.position.x ? 1f : -1f;
        ApplyKnockback(knockbackDirection);
        animator.SetTrigger("isHit");
        health -= damage;
        isInvincible = true;
        StartCoroutine(HitFlash());
        healthui.UpdateHealth(health);

        if (health <= 0)
        {
            Die();
            StartCoroutine(RespawnDelay());
        } else
        {
            StartCoroutine(InvincibilityFrames());
        }



    }

    IEnumerator InvincibilityFrames()
    {
        Color color = spriterenderer.color;
        spriterenderer.color = Color.grey;
        yield return new WaitForSeconds(2f);
        isInvincible = false;
        Debug.Log("IFrame off");
    }

    IEnumerator KnockbackRecovery()
    {
        yield return new WaitForSeconds(0.3f);
        isKnockedBack = false;
    }

    public void ApplyKnockback(float knockbackdirection)
    {
        isKnockedBack = true;
        rb.linearVelocity = new Vector2(knockbackdirection * 15f, rb.linearVelocity.y);

        StartCoroutine(KnockbackRecovery());
    }

    IEnumerator RespawnDelay()
    {
        yield return new WaitForSeconds(1f);
        Respawn();
    }

    public void setCheckPoint(Vector2 position)
    {
        respawnpoint = position;
    }

    public Vector2 getCheckPoint()
    {
        return respawnpoint;
    }


    public void Die()
    {
        isDead = true;
        rb.linearVelocity = Vector2.zero;
        playerInput.DeactivateInput();
        Debug.Log("Player Died");


    }

    IEnumerator HitFlash()
    {
        Color originalColor = spriteRenderer.color;

        while (isInvincible == true)
        {
            spriteRenderer.color = Color.grey;
            yield return new WaitForSeconds(0.2f);

            spriteRenderer.color = originalColor;
            yield return new WaitForSeconds(0.2f);
        }

        spriteRenderer.color = originalColor;
    }

    public void Respawn() 
    {
        FindAnyObjectByType<RoomManager>().RespawnPlayer(this);
    }
    public void ResetThings() 
    {
        isDead = false;
        health = 5;
        healthui.UpdateHealth(health);
        isInvincible = false;
        rb.linearVelocity = new Vector2(0, 0);

        StartCoroutine(RestoreInput());
        
        Debug.Log("Player Respawned");
    }

    IEnumerator RestoreInput()
    {
        yield return new WaitForSeconds(0.5f);
        playerInput.ActivateInput();
    }


}
