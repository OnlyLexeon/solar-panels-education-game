using UnityEngine;
using UnityEngine.EventSystems;

public class WireDragger : MonoBehaviour,
    IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    private WireNode node;

    void Start()
    {
        node = GetComponent<WireNode>();
    }

    public void OnPointerDown(PointerEventData e)
    {
        WireMinigame.instance.BeginDrag(node);
    }

    public void OnDrag(PointerEventData e)
    {
        WireMinigame.instance.DuringDrag();
    }

    public void OnPointerUp(PointerEventData e)
    {
        WireMinigame.instance.EndDrag();
    }
}
