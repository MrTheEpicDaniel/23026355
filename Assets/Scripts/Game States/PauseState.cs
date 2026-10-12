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
        if (Input.GetKeyDown(KeyCode.Return))
        {
            GameManager.state = GameManager.gameplayState;
            GameManager.hasChangedState = true;
        }
    }
    public override void OnLateUpdate() { }
}