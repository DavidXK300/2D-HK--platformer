using UnityEditor.Experimental.Rendering;
using UnityEngine;

public class IdleState : BaseState
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    protected Animator animator;
    private BossStateMachine bsm;

    private Transform target;

    protected virtual string AnimBoolName => "IsIdle";
    public IdleState(BossStateMachine stateMachine, string name) : base(stateMachine, name)
    {
        animator = stateMachine.animator;
        bsm = stateMachine;
    }


    public override void EnterState()
    {
       
         
        base.EnterState();
        animator.SetBool(AnimBoolName, true);
        Debug.Log("Entered Idle State");
        Debug.Log("isIdle " + animator.GetBool("isIdle"));
    }

    public override void UpdateLogic()
    {
        base.UpdateLogic();

        target = bsm.bossRef.getChasePlayer();

        if(target) 
        {
            stateMachine.ChangeState(bsm.walkState);
            return;
        }

        if(target && bsm.bossRef.InRangeAttackRange(target)) 
        {
            stateMachine.ChangeState(bsm.rangeState);
        } 
    }

    public override void ExitState()
    {
        base.ExitState();
        animator.SetBool(AnimBoolName, false);
    }

}
