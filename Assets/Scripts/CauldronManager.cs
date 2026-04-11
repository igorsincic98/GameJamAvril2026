using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CauldronManager : MonoBehaviour
{
    public List<GameObject> _ingredients;

    public InventoryManager _inventory;

    public GameObject _gold;

    public SlotManager _slot1;
    public SlotManager _slot2;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _inventory = GameObject.Find("Shelf").GetComponent<InventoryManager>();
        _gold = GameObject.Find("Gold");
        _slot1 = GameObject.Find("Slot1").GetComponent<SlotManager>();
        _slot2 = GameObject.Find("Slot2").GetComponent<SlotManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddIngredient(GameObject ingredient)
    {
        if (_ingredients.Count == 0)
        {
            _ingredients.Add(ingredient);
            Debug.Log(_slot1);
            _slot1.UpdateSlot(ingredient.GetComponent<Image>().sprite);
            return;
        }
        if (_ingredients.Count == 1)
        {
            _ingredients.Add(ingredient);
            _slot2.UpdateSlot(ingredient.GetComponent<Image>().sprite);
            return;
        }

    }

    public void Fusion()
    {
        if (_ingredients.IndexOf(new GameObject("Copper")) != -1 && _ingredients.IndexOf(new GameObject("Tin")) != -1)
        {
            _inventory.MineralFound(_gold);
        }
        
    }
}
