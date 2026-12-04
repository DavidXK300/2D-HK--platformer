    using UnityEngine;

    public class Intro : BaseState
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created

        protected Animator animator;
        private BossStateMachine bsm;

        public Intro(BossStateMachine stateMachine, string name) : base(stateMachine, name)
        {
            animator = stateMachine.animator;
            bsm = stateMachine;
        }
        public override void EnterState()
        {
            base.EnterState();
            animator.Play("BossIntro");
            Debug.Log("Currently in Intro State");

        }

        public override void OnAnimationFinished() 
        {
            base.OnAnimationFinished();

            stateMachine.ChangeState(bsm.idleState);
        }

        public override void ExitState()
        {
            base.ExitState();
        }

    

    }
