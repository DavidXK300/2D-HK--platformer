using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem.XR.Haptics;

public class BossDeath : BaseState
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    BossStateMachine bsm;
    protected Animator animator;

   
    public BossDeath(BossStateMachine stateMachine, string name) : base(stateMachine,  name)
    {
        bsm = stateMachine;
        animator = stateMachine.animator;
        
    }


    public override void EnterState()
    {
        base.EnterState();
        bsm.bossRef.RB.linearVelocity = new Vector2(0, 0);
        bsm.bossRef.collider.isTrigger = true;
        animator.Play("BossDeath");
        bsm.roomManager.AddBossToList(bsm.bossRef.BossID);
    }


    public override void OnAnimationFinished()
    {
        base.OnAnimationFinished();

        bsm.disabledoors.EnterAnim.Play("DoorVanish");
        bsm.disabledoors.ExitAnim.Play("DoorVanish");
    }



}
