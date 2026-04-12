using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BookManager : MonoBehaviour
{
    public float _timer;
    public GameObject _bookIcon;
    public List<GameObject> _pages;

    private void Start()
    {
        _bookIcon = GameObject.Find("BookIconButton");
        _bookIcon.GetComponent<Button>().interactable = false;
        gameObject.SetActive(false);
    }

    public void Close()
    {
        _timer = 1f;
    }

    private void Update()
    {
        if (_timer > 0f)
        {
            _timer -= Time.deltaTime;
            if (_timer <= 0f)
            {
                gameObject.SetActive(false);
            }
        }
    }

    public void BookIconActive()
    {
        _bookIcon.GetComponent<Button>().interactable = true;
    }

    public void PageFound()
    {
        
    }
}
