using UnityEngine;

public enum GameState { GAMEPLAY, PAUSE };

public class GameManager : MonoBehaviour
{
    public GameState state;
    public bool hasChangedState;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        state = GameState.GAMEPLAY;
        hasChangedState = false;
    }

    // Update is called once per frame
    void Update()
    {
        switch (state)
        {
            case GameState.GAMEPLAY:
                if (Input.GetKeyDown(KeyCode.Return))
                {
                    state = GameState.PAUSE;
                    hasChangedState = true;
                }
                break;
            case GameState.PAUSE:
                if (Input.GetKeyDown(KeyCode.Return))
                {
                    state = GameState.GAMEPLAY;
                    hasChangedState = true;
                }
                break;
            default: break;
        }

    }
    private void LateUpdate()
    {
        if (hasChangedState)
        {
            switch (state)
            {
                case GameState.GAMEPLAY:
                    Time.timeScale = 0.0f;
                    break;
                case GameState.PAUSE:
                    Time.timeScale = 1.0f;
                    break;
                default:
                    break;
            }
            hasChangedState = false;
        }

    }
}

