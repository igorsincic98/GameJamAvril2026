using UnityEngine;
using UnityEngine.Events;

public class MouseClickManager : MonoBehaviour
{
    [SerializeField] private UnityEvent _clicked;

    private BoxCollider2D _collider;
    private MouseInputManager _mouse;
    


    private void Awake()
    {
        _collider = GetComponent<BoxCollider2D>();
        _mouse = FindObjectOfType<MouseInputManager>();
        _mouse.Clicked += MouseOnClicked;
    }

    private void MouseOnClicked()
    {
        if (_collider.bounds.Contains(_mouse.WorldPosition))
        {
            _clicked?.Invoke();
        }
    }
}
