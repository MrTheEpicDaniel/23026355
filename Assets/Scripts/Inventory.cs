using UnityEngine;
using System.Collections.Generic;
using System;
using System.Linq;

public class Inventory : MonoBehaviour
{
    public Transform WorldItems;
    [SerializeField] private List<GenericItem> items = new List<GenericItem>();
    void Start()
    {
        //items = new List<string> { "d", "f", "c", "ab", "aa", "b", "e" };
        //items = AlphabeticalBubbleSort(items);
    }

    void Update()
    {
        if (GameManager.state == GameManager.gameplayState)
        {
            //    if (Input.GetKeyDown(KeyCode.Alpha1))
            //    {
            //        AddItemToInventory("GenericItem");
            //    }
            //    if (Input.GetKeyDown(KeyCode.Alpha2))
            //    {
            //        RemoveItemFromInventory("GenericItem");
            //    }
        }
    }

    public void AddItemToInventory(string itemName)
    {
        //this.items.Add(itemName);
    }

    public void AddItemToInventory(GenericItem item)
    {
        items.Add(item);
        item.OnCollect();
    }

    public void RemoveItemFromInventory(string itemName)
    {
        //this.items.Remove(itemName);
    }

    public void RemoveItemFromInventory(GenericItem item)
    {

    }

    public void RemoveItemFromInventory()
    {
        if (items.Count > 0)
        {
            GenericItem item = items[0];
            GameObject itemObject = item.gameObject;
            items.Remove(item);

            Vector3 position = GetComponent<Transform>().position + GetComponent<Transform>().forward + Vector3.up;
            Quaternion rotation = Quaternion.Euler(0, 180, 0) * GetComponent<Transform>().rotation;

            GameObject newItem = Instantiate(itemObject, position, rotation, WorldItems);
            newItem.SetActive(true);
            Destroy(itemObject);
        }
    }
    public List<GenericItem> getItems() { return items; }
    public void setItems(List<GenericItem> items) { this.items = items; }

    public void OnControllerColliderHit(ControllerColliderHit hit)
    {
        GenericItem item = hit.gameObject.GetComponent<GenericItem>();
        if (item != null)
        {
            //items.Add(item.item_name);
            //item.OnCollect();
            AddItemToInventory(item);
        }
    }

    public List<string> AlphabeticalBubbleSort(List<string> str_lst)
    {
        bool sorted = false;

        void CompareAndMove(string first_word, string second_word, int i, int j)
        {
            print("CompareAndMoveCalled");
            if (first_word[j] == second_word[j])
            {
                print("corrersponding letters are equal");
            }
            else if (first_word[j] > second_word[j])
            {
                print("first letter is larger than second letter");
                sorted = false;
                str_lst[i] = second_word;
                str_lst[i + 1] = first_word;
            }
            else
            {
                print("second letter is larger than first letter");
            }
        }

        string first_word;
        string second_word;
        int word_length;
        string temp;

        while (!sorted)
        {
            sorted = true;
            for (int i = 0; i < str_lst.Count - 1; i++)
            {

                temp = string.Empty;
                foreach (string word in str_lst)
                {
                    temp = temp + word + " ";
                }
                print(temp);

                first_word = str_lst[i];
                second_word = str_lst[i + 1];

                if (first_word.Length < second_word.Length)
                {
                    word_length = first_word.Length;
                }
                else
                {
                    word_length = second_word.Length;
                }
                for (int j = 0; j < word_length; j++)
                {
                    CompareAndMove(first_word, second_word, i, j);
                }

            }
        }
        return str_lst;
    }
}