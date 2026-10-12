using UnityEngine;
using System.Collections.Generic;

public class Inventory : MonoBehaviour
{
    private List<string> items = new List<string>();
    void Start()
    {
    }
    void Update()
    {
        if (GameManager.state == GameManager.gameplayState)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                AddItemToInventory("GenericItem");
            }
            if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                RemoveItemFromInventory("GenericItem");
            }
        }
    }
    public void AddItemToInventory(string itemName)
    {
        this.items.Add(itemName);
    }
    public void RemoveItemFromInventory(string itemName)
    {
        this.items.Remove(itemName);
    }
    public List<string> getItems() { return items; }
}
