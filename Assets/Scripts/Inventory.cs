using UnityEngine;
using System.Collections.Generic;
using System;
using System.Linq;

public class Inventory : MonoBehaviour
{
    [SerializeField] private List<string> items = new List<string>();
    string temp;
    void Start()
    {
        items = new List<string> { "d", "f", "c", "ab", "aa", "b", "e" };
        items = AlphabeticalBubbleSort(items);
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
    public void OnControllerColliderHit(ControllerColliderHit hit)
    {
        GenericItem item = hit.gameObject.GetComponent<GenericItem>();
        if (item != null)
        {
            items.Add(item.item_name);
            item.OnCollect();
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