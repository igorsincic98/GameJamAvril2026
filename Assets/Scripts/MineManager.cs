using UnityEngine;

public class MineManager : MonoBehaviour
{
    public InventoryManager _inventory;
    public int _mineLevel;
    public GameObject _copper;
    public GameObject _nickel;
    public GameObject _uranium;

    public GameObject _note2;
    public GameObject _note5;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _mineLevel = 1;
        _inventory = GameObject.Find("Shelf").GetComponent<InventoryManager>();
        _copper = GameObject.Find("Copper");
        _uranium = GameObject.Find("Uranium");
        _nickel = GameObject.Find("Nickel");
        _note2 = GameObject.Find("Note2");
        _note5 = GameObject.Find("Note5");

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
                _inventory.MineralFound(_uranium);
                _note2.SetActive(true);
                _note2.GetComponent<Animator>().SetTrigger("Find");
                _note2.GetComponent<NoteManager>().Find();
                _mineLevel = 0;
                break;
            case 2:
                _inventory.MineralFound(_nickel);
                _note5.SetActive(true);
                _note5.GetComponent<Animator>().SetTrigger("Find");
                _note5.GetComponent<NoteManager>().Find();
                _mineLevel = 0;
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
