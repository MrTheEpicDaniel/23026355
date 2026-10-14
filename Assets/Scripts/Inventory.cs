using UnityEngine;
using System.Collections.Generic;

public class Inventory : MonoBehaviour
{
    [SerializeField] private List<string> items = new List<string>();
    void Start()
    {
        List<string> pizza = new List<string>();
        items = 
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
    public void setItems(List<string> items) { this.items = items; }

    public bool AlphabeticalBubbleSort(List<string> str_lst)
    {
        bool sorted = false;
        while (!sorted)
        {
            for (int i = 0; i < str_lst.Count - 1; i++)
            {
                sorted = true;
                if (str_lst[i][0] > str_lst[i + 1][0])
                {
                    sorted = false;
                    string temp_str = str_lst[i];
                    str_lst[i] = str_lst[i + 1];
                    str_lst[i + 1] = temp_str;
                }
            }
        }
        return true;
    }
}
