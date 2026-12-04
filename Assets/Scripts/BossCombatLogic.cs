using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;

public class BossCombatLogic : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private Transform attackPoint;

    private Boss boss;

    public float lastAttackTime;

    
    void Start()
    {
        boss = GetComponent<Boss>();
        attackPoint = boss.transform.Find("AttackPoint");

    }

    // Update is called once per frame
    void Update()
    {

    }


    public bool CanRangeAttack() 
    {
        return Time.time >= lastAttackTime + boss.bossCooldown;
    }


    public void BossDies() 
    {
        Boss boss = GetComponentInParent<Boss>();
        if(boss != null) 
        {
            Destroy(boss.gameObject);
        }
    }
    public void RangedAttack()
    {
        if (!CanRangeAttack())
            return;

        lastAttackTime = Time.time;

        float directionX = boss.CurrentTarget.position.x - attackPoint.position.x;

        Vector2 firedirection = new Vector2(Mathf.Sign(directionX), 0f);

        GameObject newProjectile = Instantiate(boss.ProjectilePrefab, attackPoint.position,Quaternion.identity);
        Projectile projectile = newProjectile.GetComponent<Projectile>();
        SpriteRenderer projectileSprite = newProjectile.GetComponent<SpriteRenderer>();

        if (firedirection.x > 0)
        {
            projectileSprite.flipX = false;
        }
        else if (firedirection.x < 0)
        {
            projectileSprite.flipX = true;
        }

        Rigidbody2D projectileRB = newProjectile.GetComponent<Rigidbody2D>();
        projectileRB.linearVelocity = firedirection * boss.ProjectileSpeed;

    }


}
