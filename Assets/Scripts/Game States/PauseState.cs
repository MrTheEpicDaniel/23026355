using UnityEngine;

public class PauseState : GameState
{
    public override void OnEnter()
    {
        Time.timeScale = 0.0f;
        GameManager.hasChangedState = false;
    }
    public override void OnExit() { }
    public override void OnUpdate()
    {
    }
    public override void OnLateUpdate() { }
}