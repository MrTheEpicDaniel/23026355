using UnityEngine;

public class GameplayState : GameState
{
    public override void OnEnter()
    {
        Time.timeScale = 1.0f;
        GameManager.hasChangedState = false;
    }
    public override void OnExit() { }
    public override void OnUpdate()
    {
        if (Input.GetKeyDown(KeyCode.Return))
        {
            GameManager.state = GameManager.pauseState;
            GameManager.hasChangedState = true;
        }
    }
    public override void OnLateUpdate() { }
}