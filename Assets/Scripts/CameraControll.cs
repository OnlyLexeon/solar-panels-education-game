using UnityEngine;

public class CameraControll : MonoBehaviour
{
    public float dragSpeed = 0.1f;   // Adjust for sensitivity
    public float minX, maxX, minY, maxY;

    private Vector2 dragOrigin;
    private Camera cam;
    void Start()
    {
        cam = Camera.main;
    }
    void Update()
    {
        if (CleaningSystem.instance.currentlyCleaning || WireMinigame.instance.currentlyFixing) return;

        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                dragOrigin = touch.position;
                return;
            }

            if (touch.phase == TouchPhase.Moved)
            {
                Vector3 difference = touch.position - dragOrigin;
                Vector3 move = new Vector3(-difference.x * dragSpeed, -difference.y * dragSpeed, 0);
                transform.Translate(move * Time.deltaTime, Space.World);
                dragOrigin = touch.position;

                ClampCamera();
            }
        }
    }
    void ClampCamera()
    {
        float vertExtent = cam.orthographicSize;
        float horzExtent = vertExtent * Screen.width / Screen.height;

        float clampedX = Mathf.Clamp(transform.position.x, minX + horzExtent, maxX - horzExtent);
        float clampedY = Mathf.Clamp(transform.position.y, minY + vertExtent, maxY - vertExtent);

        transform.position = new Vector3(clampedX, clampedY, transform.position.z);
    }
}