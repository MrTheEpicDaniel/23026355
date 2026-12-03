using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCharacterController : StarterAssets.ThirdPersonController
{
    void OnPause(InputValue value)
    {
        if (value.isPressed)
        {
            Debug.Log("Pause Input Pressed");
        }
        GameObject.FindAnyObjectByType<GameManager>().OnPause();
    }
    void OnRemoveItem(InputValue value)
    {
        if (value.isPressed)
        {
            Debug.Log("Remove Item");
            if (GameManager.state == GameManager.gameplayState)
            {
                FindAnyObjectByType<Inventory>().RemoveItemFromInventory();
            }
        }
    }
}
