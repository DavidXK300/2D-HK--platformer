using UnityEngine;

public class BossWalk : BaseState
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected Animator animator;
    private BossStateMachine bsm;
    private Rigidbody2D RB;

    private Transform target;
    protected virtual string AnimBoolName => "IsWalking";

    public BossWalk(BossStateMachine stateMachine, string name) : base(stateMachine, name)
    {
        animator = stateMachine.animator;
        RB = stateMachine.RB;
        bsm = stateMachine;
        

    }

    public override void EnterState()
    {
        base.EnterState();
        animator.SetBool(AnimBoolName, true);
        Debug.Log("Currently in Walking State");
        Debug.Log("IsWalking" + animator.GetBool("IsWalking"));
        
        
    }
    public override void UpdateLogic()
    {
        base.UpdateLogic();
        target = bsm.bossRef.getChasePlayer();
        if(!target) 
        {
            stateMachine.ChangeState(bsm.idleState);
            return;
        }




        if (bsm.bossRef.InRangeAttackRange(target) && bsm.combat.CanRangeAttack())
        {
            stateMachine.ChangeState(bsm.rangeState);
            return;
        }


    }
    public override void UpdatePhysics()
    {
        

       
        target = bsm.bossRef.getChasePlayer();
        bsm.bossRef.CurrentTarget = target;
        if (target == null)
        {
            RB.linearVelocity = new Vector2(0, RB.linearVelocity.y);
            return;
        }

        bsm.bossRef.FaceTarget(target);
      
        base.UpdatePhysics();
        RB.linearVelocity = new Vector2(bsm.bossRef.bossSpeed * bsm.bossRef.Facingdirection, bsm.bossRef.RB.linearVelocity.y); 
    }

    public override void ExitState()
    {
        Debug.Log("Leaving Walk State");
        base.ExitState();
        animator.SetBool(AnimBoolName, false);
    }

}
