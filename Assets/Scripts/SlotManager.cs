using UnityEngine;
using UnityEngine.UI;

public class SlotManager : MonoBehaviour
{
    public Image _slot;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameObject.SetActive(false);
        _slot = GetComponent<Image>();    
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateSlot(Sprite icon)
    {
        gameObject.SetActive(true);
        _slot.sprite = icon;
    }

    public void Clear()
    {
        _slot.sprite = null;
        gameObject.SetActive(false);
    }
}
