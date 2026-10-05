using UnityEngine;
public class GameManager : MonoBehaviour
{
    public static GameState state;
    public static PauseState pauseState;
    public static GameplayState gameplayState;
    public static bool hasChangedState;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pauseState = new PauseState();
        gameplayState = new GameplayState();
        state = pauseState;
        hasChangedState = false;
    }

    // Update is called once per frame
    void Update()
    {
        state.OnUpdate();
    }
    private void LateUpdate()
    {
        state.OnLateUpdate();

        if (hasChangedState) { state.OnEnter(); }
    }
}

public class GameState
{
    public virtual void OnEnter() { }
    public virtual void OnExit() { }
    public virtual void OnUpdate() { }
    public virtual void OnLateUpdate() { }
}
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

