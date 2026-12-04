using UnityEngine;

public class StateMachine : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    protected BaseState currentState;
    void Start()
    {
        currentState = GetInitialState();
        currentState?.EnterState();

    }

    // Update is called once per frame
    void Update()
    {
        if(currentState != null)
        {
            currentState.UpdateLogic();
        }
    }   

    private void FixedUpdate()
    {
        if (currentState != null)
        {
            currentState.UpdatePhysics();
        }
    }

    public void ChangeState(BaseState newstate)
    {

        currentState?.ExitState();
        currentState = newstate;
        currentState?.EnterState();
    }

    protected virtual BaseState GetInitialState()
    {
        return null;
    }

}
