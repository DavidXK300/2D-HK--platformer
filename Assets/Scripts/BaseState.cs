using Unity.VisualScripting;
using UnityEngine;

public class BaseState
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

public string name;
protected StateMachine stateMachine;

public BaseState(StateMachine stateMachine, string name)
{
    this.stateMachine = stateMachine;
    this.name = name;
}
    // Update is called once per frame
   public virtual void EnterState() { } 

   public virtual void UpdatePhysics() { }

    public virtual void OnAnimationFinished() { }

public virtual void UpdateLogic() { }

    public virtual void ExitState() { }
}
