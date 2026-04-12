using System;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class BookManager : MonoBehaviour
{
    public float _timer;
    public GameObject _bookIcon;
    public List<GameObject> _pages;
    public GameObject _pageDisplayed;
    public int index;
    public GameObject _nextButton;
    public GameObject _previousButton;
    public GameObject _bookTitle;

    private void Start()
    {
        _nextButton = GameObject.Find("Next");
        _previousButton = GameObject.Find("Previous");
        _bookIcon = GameObject.Find("BookIconButton");
        _bookIcon.GetComponent<Button>().interactable = false;
        _bookTitle = GameObject.Find("BookTitle");
        _pageDisplayed = GameObject.Find("TextBook1");
        _pages.Add(_bookTitle);
        _bookTitle.SetActive(false);
        index = 0;
        _pageDisplayed.GetComponent<TextMeshProUGUI>().text = _pages[index].GetComponent<TextMeshProUGUI>().text;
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

    public void NextPage()
    {
        _pageDisplayed.GetComponent<TextMeshProUGUI>().text = _pages[index+1].GetComponent<TextMeshProUGUI>().text;
        index += 1;
    }
    public void PreviousPage()
    {
        _pageDisplayed.GetComponent<TextMeshProUGUI>().text = _pages[index-1].GetComponent<TextMeshProUGUI>().text;
        index -= 1;
    }

    public void PageFound(GameObject newPage)
    {
        _pages.Add(newPage);
        index += 1;
        _pageDisplayed.GetComponent<TextMeshProUGUI>().text = _pages[index].GetComponent<TextMeshProUGUI>().text;

    }
}
