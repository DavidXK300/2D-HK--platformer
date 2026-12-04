using JetBrains.Annotations;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    public Animator animator;
    public Transform AttackPoint;
    private bool attackQueued = false;
    public bool canAttack = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>(true);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnAttack(InputValue value)
    {
        if (!value.isPressed)
            return;

        if (!canAttack)
        {
            attackQueued = true;
            return;
        }

        StartAttack();
    }

    private void StartAttack()
    {
        canAttack = false;
        animator.SetTrigger("Attack");
    }

    public void DealDamage() { 
            Collider2D attacked = Physics2D.OverlapCircle(AttackPoint.position, 1.5f, LayerMask.GetMask("Enemy", "Boss"));
        if (attacked == null)
            return;


        Enemies enemy = attacked.GetComponentInParent<Enemies>();

        if(enemy!=null) 
        {
            enemy.TakeDamage(1, AttackPoint);
            return;
        }

        Boss boss = attacked.GetComponentInParent<Boss>();

        if(boss!=null) 
        {
            boss.TakeDamage(1, AttackPoint);
            return;
        }
    }

    public void AttackFinished()
{
    if (attackQueued)
    {
        attackQueued = false;
        StartAttack();
    }
    else
    {
        canAttack = true;
    }
}
}
