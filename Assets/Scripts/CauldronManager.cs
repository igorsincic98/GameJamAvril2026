using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CauldronManager : MonoBehaviour
{
    public List<GameObject> _ingredients;

    public InventoryManager _inventory;

    public GameObject _gold;
    public GameObject _copper;
    public GameObject _tin;
    public GameObject _nickel;
    public GameObject _iodine;
    public GameObject _note6;
    public AudioSource _audio;

    public SlotManager _slot1;
    public SlotManager _slot2;

    public GameObject _fuse;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _inventory = GameObject.Find("Shelf").GetComponent<InventoryManager>();
        _gold = GameObject.Find("Gold");
        _slot1 = GameObject.Find("Slot1").GetComponent<SlotManager>();
        _slot2 = GameObject.Find("Slot2").GetComponent<SlotManager>();
        _copper = GameObject.Find("Copper");
        _tin = GameObject.Find("Tin");
        _nickel = GameObject.Find("Nickel");
        _iodine = GameObject.Find("Iodine");
        _note6 = GameObject.Find("Note6");
        _fuse = GameObject.Find("Fuse");
        _audio = GetComponent<AudioSource>();
        _fuse.GetComponent<Image>().color = Color.gray2;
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
            _fuse.GetComponent<Image>().color = Color.white;
            return;
        }

    }

    public void Fusion()
    {
        if (_ingredients.Contains(_copper) && _ingredients.Contains(_tin) && _gold.activeSelf==false)
        {
            _audio.Play();
            _inventory.MineralFound(_gold);
        }
        if (_ingredients.Contains(_iodine) && _ingredients.Contains(_nickel) &&  _tin.activeSelf == false)
        {
            _audio.Play();
            _inventory.MineralFound(_tin);
            _note6.SetActive(true);
            _note6.GetComponent<Animator>().SetTrigger("Find");
            _note6.GetComponent<NoteManager>().Find();

        }
        _slot1.Clear();
        _slot2.Clear();
        _ingredients.Clear();
        _fuse.GetComponent<Image>().color = Color.gray2;

    }
}
