
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DragAndDrop : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler
{
    public RectTransform _rectTransform;
    public Image _image;
    public Sprite _sprite;
    public Vector3 _initPosition;
    public CircleCollider2D _collisionSphere;
    public bool _readyToDrop;
    public bool _readyToMine;
    public bool _readyToTime;
    public bool _readyToDissolve;
    public CauldronManager _cauldron;
    public MineManager _mine;
    public HourglassManager _hourglass;
    public WaterManager _jug;
    public GameObject _ingredient;
    public GameObject _tag;
    public AudioSource _audio;

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (Time.timeScale == 1)
        {
            _audio.Play();
            CursorLockMode _lockMode = CursorLockMode.Locked;
            Cursor.visible = false;
            _image.color = new Color(255, 255, 255, 170);
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        _rectTransform.anchoredPosition += eventData.delta;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        CursorLockMode _lockMode = CursorLockMode.None;
        Cursor.visible = true;
        _image.color = new Color(255, 255, 255, 255);
        transform.position = _initPosition;
        if (_readyToDrop == true)
        {
            _cauldron.AddIngredient(_ingredient);
        }

        if (_readyToMine == true)
        {
            _mine.AddMaterial();
        }

        if (_readyToTime == true)
        {
            _hourglass.AddMaterial(_ingredient);
        }

        if (_readyToDissolve == true)
        {
            _jug.AddMaterial(_ingredient);
        }

        _readyToDrop = false;
        _readyToMine = false;
        _readyToTime = false;
        _readyToDissolve = false;
    }

    // Update is called once per frame
    void Start()
    {
        _audio = GetComponent<AudioSource>();
        _image = gameObject.GetComponent<Image>();
        _rectTransform = gameObject.GetComponent<RectTransform>();
        _initPosition = transform.position;
        _collisionSphere = gameObject.GetComponent<CircleCollider2D>();
        _cauldron = GameObject.Find("Cauldron").GetComponent<CauldronManager>();
        _mine = GameObject.Find("Mine").GetComponent<MineManager>();
        _hourglass = GameObject.Find("Hourglass").GetComponent<HourglassManager>();
        _jug = GameObject.Find("Jug").GetComponent<WaterManager>();
        _ingredient = gameObject;
        _sprite = gameObject.GetComponent<Image>().sprite;
        _tag = GameObject.Find("Tag" + gameObject.name);
        _tag.SetActive(false);
        if (CompareTag("Transmutable"))
        {
            gameObject.SetActive(false);
        }
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Cauldron") && gameObject.CompareTag("Transmutable"))
        {
            _readyToDrop = true;
        }

        if (other.CompareTag("Mine") && gameObject.CompareTag("Pickaxe"))
        {
            _readyToMine = true;
        }

        if (other.CompareTag("Hourglass") && gameObject.CompareTag("Transmutable"))
        {
            Debug.Log("Contak Hourglass");
            _readyToTime = true;
        }

        if (other.CompareTag("Jug") && gameObject.CompareTag("Transmutable"))
        {
            Debug.Log("Contak Jug");
            _readyToDissolve = true;
        }


    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _tag.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _tag.SetActive(false);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        _readyToDrop = false;
        _readyToMine = false;
        _readyToTime = false;
        _readyToDissolve = false;
    }
}