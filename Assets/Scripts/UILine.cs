using UnityEngine;
using UnityEngine.UI;

public class UILine : MonoBehaviour
{
    public RectTransform rect;
    public Image lineImage;

    public void SetPoints(Vector3 start, Vector3 end)
    {
        rect.position = start;

        Vector3 dir = end - start;
        float dist = dir.magnitude * 0.5f;

        rect.sizeDelta = new Vector2(dist, rect.sizeDelta.y);

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        rect.rotation = Quaternion.Euler(0, 0, angle);
    }
}
