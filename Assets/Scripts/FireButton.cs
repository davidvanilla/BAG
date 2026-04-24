

using UnityEngine;
using UnityEngine.EventSystems;

public class FireButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public bool isHolding;

    public void OnPointerDown(PointerEventData eventData)
    {
        isHolding = true;
        GameEvents.TriggerFire();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isHolding = false;
        GameEvents.TriggerCancelFire();
    }
}