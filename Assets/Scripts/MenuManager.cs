using System;
using UnityEditor;
using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public GameObject _play;
    public GameObject _exit;
    public GameObject _note1;
    public GameObject _book;
    public AudioSource _audio;
    public AudioClip _audioClip;

    private void Awake()
    {
        _play = GameObject.Find("Play");
        _exit = GameObject.Find("Exit");
        _note1 = GameObject.Find("Note1");
        _book = GameObject.Find("BookDisplay");
        _audio = GameObject.Find("Canvas").GetComponent<AudioSource>();
        Time.timeScale = 0;
    }

    public void Exit()
    {
        Application.Quit();
    }

    public void Play()
    {
        _audio.clip = _audioClip;
        _audio.Play();
        _play.SetActive(false);
        _exit.SetActive(false);
        Time.timeScale = 1;
        _note1.SetActive(true);
        _note1.GetComponent<Animator>().SetTrigger("Find");
        _note1.GetComponent<NoteManager>().Find();
        _book.GetComponent<BookManager>().BookIconActive();

    }
}
