using UnityEngine;

public class IdleState : State
{

    private StateMachine stateMachine;

    public IdleState(StateMachine stateMachine)
    {
        this.stateMachine = stateMachine;
    }
    public void Enter()
    {
        Debug.Log("Entered Idle State");
    }

    public void Execute()
    {
        if(Input.GetMouseButton(1))
        {
            stateMachine.ChangeState(new BuildingState(stateMachine));
        }

        Debug.Log("Idle State Active");
    }

    public void Exit()
    {
        Debug.Log("Exited Idle State");
    }
}
