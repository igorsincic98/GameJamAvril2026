using System;
using System.Collections.Generic;
using UnityEngine;

public class WaterManager : MonoBehaviour
{

    public InventoryManager _inventory;
    public GameObject _copper;
    public GameObject _iodine;

    private void Start()
    {
        _inventory = GameObject.Find("Shelf").GetComponent<InventoryManager>();
        _copper = GameObject.Find("Copper");
        _iodine = GameObject.Find("Iodine");
    }


    public void AddMaterial(GameObject material)
    {
        if (material.name == "Lead")
        {
            _inventory.MineralFound(_copper);
            _inventory.MineralFound(_iodine);
        }
    }


}
