using UnityEngine;
using UnityEngine.UI;

public class SlotManager : MonoBehaviour
{
    public Image _slot;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _slot = GetComponent<Image>();    
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateSlot(Sprite icon)
    {
        _slot.sprite = icon;
    }
}
