    using Unity.VisualScripting;
using UnityEditor.AnimatedValues;
using UnityEngine;

public class RangedAttack : BaseState
{

    protected string AnimBoolName => "isFiring";
    Animator animator;
    BossStateMachine bsm;
    private Transform target;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public RangedAttack(BossStateMachine stateMachine, string name) : base(stateMachine, name)
    {
        bsm = stateMachine;
        animator = stateMachine.animator;
    }

    public override void EnterState()
    {
        base.EnterState();

        Debug.Log("entering attack state");
        bsm.RB.linearVelocity = Vector3.zero;
        animator.SetBool(AnimBoolName, true);

    }

    public override void OnAnimationFinished()
    {
        base.OnAnimationFinished();

        animator.SetBool(AnimBoolName, false);

        Transform target = bsm.bossRef.getChasePlayer();

        if (target != null)
        {
            stateMachine.ChangeState(bsm.walkState);
        }
        else
        {
            stateMachine.ChangeState(bsm.idleState);
        }
    }


    public override void ExitState()
    {
        base.ExitState();
        animator.SetBool(AnimBoolName, false);
    }
}
