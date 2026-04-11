using System;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public GameObject mineral;
    public GameObject _uranium;
    public void MineralFound(GameObject mineralSignal)
    {
        mineral = mineralSignal;
        mineral.SetActive(true);
        mineral = null;
    }

    private void FirstNote()
    {
        _uranium = GameObject.Find("Uranium");
        _uranium.SetActive(true);
    }
}
