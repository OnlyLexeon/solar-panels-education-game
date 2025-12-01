using UnityEngine;
using UnityEngine.EventSystems;

public class SolarPanelClickHandler : MonoBehaviour
{
    public Camera cam;
    public LayerMask panelMask;

    void Update()
    {
        //mobile
        if (Input.touchCount > 0)
        {
            Touch t = Input.GetTouch(0);
            if (t.phase == TouchPhase.Began)
                TryClick(t.position);
        }

        ////pc
        //if (Input.GetMouseButtonDown(0))
        //{
        //    TryClick(Input.mousePosition);
        //}
    }

    void TryClick(Vector2 screenPos)
    {
        Vector2 worldPos = cam.ScreenToWorldPoint(screenPos);

        //raycast only solar panels
        RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.zero, Mathf.Infinity, panelMask);

        if (hit.collider == null)
            return;

        SolarPanel panel = hit.collider.GetComponent<SolarPanel>();
        if (panel != null && panel.ShouldBeAbleToInteract())
        {
            panel.OnClicked();
        }
    }
}
