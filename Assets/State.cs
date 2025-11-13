using UnityEngine;

public interface State
{
    void Enter();
    void Execute();
    void Exit();
}
