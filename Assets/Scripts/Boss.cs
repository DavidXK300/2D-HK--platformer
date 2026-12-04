using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEditor.Tilemaps;
using UnityEngine;





    public class Boss : MonoBehaviour
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        public Rigidbody2D RB { get; private set; }

        public Animator animator { get; private set; }

        public float health;
        public float bossSpeed;
        public float knockbackForce;
        public int Facingdirection = 1;
        public float chaseRange;

    public string BossID = "GateHouseBoss";

    public Transform CurrentTarget;

        public Transform player;
    public SpriteRenderer spriteRenderer;

    public float rangeAttackRange = 5;

    public float bossCooldown = 10;

  



        public Transform attackPoint;
        public BossStateMachine bossStateMachine { get; private set; }

    public GameObject ProjectilePrefab => projectilePrefab;

    [SerializeField] private GameObject projectilePrefab;

    [SerializeField] private float projectileSpeed = 8f;

   
    public float ProjectileSpeed => projectileSpeed;

    public Collider2D collider;

    [SerializeField] private BossEnabler bossEnabler;





    private void Awake()
        {
            RB = GetComponent<Rigidbody2D>();
            animator = GetComponentInChildren<Animator>(true);
            bossStateMachine = GetComponent<BossStateMachine>();
            player = GameObject.FindGameObjectWithTag("Player").transform;
        spriteRenderer = GetComponent<SpriteRenderer>();

        collider = GetComponentInParent<Collider2D>();
     


        }

        public void OnAnimationFinished()
        {
            bossStateMachine.OnAnimationFinished();
        }
        void Start()
        {
        
        }

        public bool InRangeAttackRange(Transform target) 
    {
        if (!target) 
        {
            return false ;
        }

        float distance = Vector2.Distance(target.position, attackPoint.position);

        return distance <= rangeAttackRange;


    }
        public Transform getChasePlayer()
        {
            Collider2D pAttacked = Physics2D.OverlapCircle(transform.position, chaseRange, LayerMask.GetMask("Player"));
     

            if(!pAttacked) 
        {
            return null;
        }

        return pAttacked.transform;
            

        }

    public void ReturnCameraToPlayer()
    {
        bossEnabler.ReturnCameraToPlayer();
    }

    public void FaceTarget(Transform target) 
    {
        float difference = transform.position.x - target.position.x;

        int direction = difference > 0 ? -1 : 1;

        if (direction > 0)
        {
            spriteRenderer.flipX = false;
        }
        else if (direction < 0)
        {
            spriteRenderer.flipX = true;
        }

        if (direction != Facingdirection) 
        {
            TurnAround();
        }

    }

    // Update is called once per frame

    public void TurnAround()
    {
        Facingdirection *= -1;
        
    
    }

    private bool isDead;

    public void TakeDamage(int damage, Transform attacker)
    {
        if (isDead)
            return;

        health -= damage;

        float knockbackDirection =
            transform.position.x > attacker.position.x ? 1f : -1f;

        RB.linearVelocity = new Vector2(
            knockbackDirection * knockbackForce,
            RB.linearVelocity.y
        );

        animator.SetTrigger("isHit");

        if (health <= 0)
        {
            health = 0;
            isDead = true;
            bossStateMachine.ChangeState(bossStateMachine.deathState);

            // Transition to the Death state here.
        }
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Damage dealth by" + gameObject.name);

            collision.gameObject.GetComponent<Player2>().TakeDamage(1, transform);
        }
    }

}
