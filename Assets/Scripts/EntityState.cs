using UnityEngine;

public class EntityState
{
    protected StateMachine stateMachine;
    protected string stateName;

    protected EntityState(StateMachine stateMachine, string stateName)
    {
        this.stateMachine = stateMachine;
        this.stateName = stateName;
    }

    public virtual void Enter()
    {
        //everytime state will be changed, this will be called
        Debug.Log($"Entering state: {stateName}");
    }

    public virtual void Update()
    {
        // run logic for this state
        Debug.Log($"Updating state: {stateName}");
    }

    public virtual void Exit()
    {
        // this will be called when exiting the state and changing to a new one
        Debug.Log($"Exiting state: {stateName}");
    }
}