using System;
using UnityEditor;
using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public GameObject _play;
    public GameObject _exit;
    public GameObject _note1;
    public GameObject _book;

    private void Start()
    {
        _play = GameObject.Find("Play");
        _exit = GameObject.Find("Exit");
        _note1 = GameObject.Find("Note1");
        _book = GameObject.Find("BookDisplay");
        Time.timeScale = 0;
    }

    public void Exit()
    {
        Application.Quit();
    }

    public void Play()
    {
        _play.SetActive(false);
        _exit.SetActive(false);
        Time.timeScale = 1;
        _note1.SetActive(true);
        _note1.GetComponent<Animator>().SetTrigger("Find");
        _book.GetComponent<BookManager>().BookIconActive();

    }
}
