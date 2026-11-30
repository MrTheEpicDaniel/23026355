using UnityEngine;

public class GenericItem : MonoBehaviour
{
    public string item_name;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnCollect()
    {
        gameObject.SetActive(false);
    }
}
