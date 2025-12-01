using UnityEngine;
using UnityEngine.Events;

public class ButtonByCollider : MonoBehaviour
{
    public UnityEvent onClick;
    private void OnMouseDown()
    {
        onClick.Invoke();
    }
}
