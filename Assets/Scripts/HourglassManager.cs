using UnityEngine;

public class HourglassManager : MonoBehaviour
{
    public InventoryManager _inventory;
    private GameObject material;
    private GameObject _uranium;
    private GameObject _copper;
    private GameObject _iodine;
    private GameObject _lead;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _inventory = GameObject.Find("Shelf").GetComponent<InventoryManager>();
        _copper = GameObject.Find("Copper");
        _iodine = GameObject.Find("Iodine");
        _uranium = GameObject.Find("Uranium");
        _lead = GameObject.Find("Lead");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddMaterial(GameObject material)
    {
        if (material.name == "Uranium")
        {
            _inventory.MineralFound(_lead); }
    }
}
