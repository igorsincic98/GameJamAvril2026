using UnityEngine;

public class MineManager : MonoBehaviour
{
    public InventoryManager _inventory;
    private int _mineLevel;
    private GameObject _copper;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _mineLevel = 1;
        _inventory = GameObject.Find("Shelf").GetComponent<InventoryManager>();
        _copper = GameObject.Find("Copper");

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddMaterial()
    {
        switch (_mineLevel)
        {
            case 1:
                //_inventory.MineralFound(_iron);
                break;
            case 2:
                //_inventory.MineralFound(X);
                break;
            case 3:
                //_inventory.MineralFound(X);
                break;
            case 4:
                //_inventory.MineralFound(X);
                break;
        }
    }
}
