using UnityEngine;

public class stateMachine
{
    public EntityState currentState {  get; private set; }
    public bool canChangeState;

    public void Initialize(EntityState startstate)
    {
        canChangeState = true;
        currentState = startstate;
        currentState.Enter();
    }

    public void ChangeState(EntityState newState)
    {
        if (canChangeState == false)
            return;

        currentState.Exit();
        currentState = newState;
        currentState.Enter();
    }

    public void updateActiveState()
    {
        currentState.Update();
    }

    public void SwitchOffStateMachine() => canChangeState = false;
}
