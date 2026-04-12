using System;
using System.Collections.Generic;
using UnityEngine;

public class WaterManager : MonoBehaviour
{

    public InventoryManager _inventory;
    public GameObject _copper;
    public GameObject _iodine;
    public GameObject _note4;
    public GameObject _mine;
    public AudioSource _audio;

    private void Awake()
    {
        _inventory = GameObject.Find("Shelf").GetComponent<InventoryManager>();
        _copper = GameObject.Find("Copper");
        _iodine = GameObject.Find("Iodine");
        _note4 = GameObject.Find("Note4");
        _mine = GameObject.Find("Mine");
        _audio = GetComponent<AudioSource>();
    }


    public void AddMaterial(GameObject material)
    {
        if (material.name == "Lead")
        {
            _audio.Play();
            _inventory.MineralFound(_copper);
            _inventory.MineralFound(_iodine);
            _note4.SetActive(true);
            _note4.GetComponent<Animator>().SetTrigger("Find");
            _note4.GetComponent<NoteManager>().Find();
            _mine.GetComponent<MineManager>()._mineLevel = 2;


        }
    }


}
