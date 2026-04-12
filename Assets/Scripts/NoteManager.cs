using UnityEngine;
using UnityEngine.UI;

public class NoteManager : MonoBehaviour
{
    public float _timer;
    public GameObject _bookIcon;

    private void Start()
    {
        _bookIcon = GameObject.Find("BookIconButton");
        gameObject.SetActive(false);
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
        
    }
}
