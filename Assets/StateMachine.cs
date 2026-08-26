using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;


public interface IState
{
    void Enter();
    void Tick();
    void FixedTick(); 
    void Exit();
}

public class StateMachine 
{
    public IState currentState;

    public void ChangeState(IState newState)
    {
        currentState?.Exit();
        currentState = newState;
        currentState?.Enter();
    }

    public void Tick() => currentState?.Tick();
    public void FixedTick() => currentState?.FixedTick();
}
