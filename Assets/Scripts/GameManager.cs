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
        state = gameplayState;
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
    public void OnPause()
    {
        if (state == pauseState)
        {
            state = gameplayState;
            hasChangedState = true;
        }
        else if (state == gameplayState)
        {
            state = pauseState;
            hasChangedState= true;
        }
    }
}