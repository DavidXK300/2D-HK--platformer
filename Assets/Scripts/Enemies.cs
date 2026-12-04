using Unity.Burst.CompilerServices;
using UnityEngine;
using System.Collections;

public class Enemies : MonoBehaviour
{
    public SpriteRenderer spriterenderer;
    Animator animator;
    bool isHit;
    private EnemyMovement enemyMovement;
    public string EnemyID;

     

    private void Awake()
    {
        spriterenderer = GetComponentInChildren<SpriteRenderer>(true);
        animator = GetComponentInChildren<Animator>(true);
        enemyMovement = GetComponent<EnemyMovement>();
    }

   

    public int health;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(FindAnyObjectByType<RoomManager>().CheckEnemyDead(EnemyID))
        {
            Destroy(gameObject);
        }
    }


    public void TakeDamage(int damage, Transform attacker)
    {
        float knockbackDirection =
    transform.position.x > attacker.position.x ? 1f : -1f;

        health -= damage;
        enemyMovement.ApplyKnockBack(knockbackDirection);
      
        animator.SetTrigger("isHit");
        StartCoroutine(HitFlash());
        if (health <= 0)
        {
            Destroy(gameObject);
            FindAnyObjectByType<RoomManager>().AddEnemyToList(EnemyID);
        } 
    }

    IEnumerator HitFlash() 
    {
        Color color = spriterenderer.color;
        spriterenderer.color = Color.grey; 
        yield return new WaitForSeconds(0.2f);
        spriterenderer.color = color;
        isHit = false;


    }
     // Update is called once per frame
    void Update()
    {
        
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
