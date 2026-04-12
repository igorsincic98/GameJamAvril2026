using UnityEngine;
using UnityEngine.UI;

public class NoteManager : MonoBehaviour
{
    public float _timer;
    public GameObject _bookIcon;
    public GameObject _bookDisplay;
    public GameObject _noteText;
    
    private void Awake()
    {
        _noteText = GameObject.Find("Text"+gameObject.name);
        _bookDisplay = GameObject.Find("BookDisplay");
        _bookIcon = GameObject.Find("BookDisplay");
    }

    public void PutAway()
    {
        _bookIcon.GetComponent<BookManager>().BookIconActive();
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

    public void Find()
    {
        _bookIcon.GetComponent<BookManager>().PageFound(_noteText);
    }
}
