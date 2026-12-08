using UnityEngine;
using UnityEngine.EventSystems;

public class HoverSound : MonoBehaviour, IPointerEnterHandler
{
    public void OnPointerEnter(PointerEventData eventData) // when enter button
    {
        SoundManager.instance.PlayHover(); // play sfx
    }
}
