using UnityEngine;

public class BuildingState : State
{

    private StateMachine stateMachine;

    public BuildingState(StateMachine stateMachine)
    {
        this.stateMachine = stateMachine;
    }

    public void Enter()
    {
        Debug.Log("Entered Building Mode");
    }

    public void Execute()
    {
        if(!Input.GetMouseButton(1))
        {
            stateMachine.ChangeState(new IdleState(stateMachine));
        }

        

        Debug.Log("Building Mode Active");
    }

    public void Exit()
    {
        Debug.Log("Exited Building Mode");
    }

    
}
