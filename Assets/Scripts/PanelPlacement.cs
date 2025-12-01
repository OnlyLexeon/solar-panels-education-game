using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class PanelPlacement : MonoBehaviour
{
    public LayerMask gridMask; // Assign your ground layer
    public Color validColor = Color.green;
    public Color invalidColor = Color.red;
    public Button shopButton, cancelButton, confirmButton;
    private GameObject currentPreview;
    private SpriteRenderer previewRenderer;
    private GameObject itemPrefab;
    private bool isConfirmButtonPressed; // Flag to track confirm button press

    private bool isMoveMode = false;
    private GameObject panelToMove;
    private Vector3 originalPosition;

    public static PanelPlacement instance;

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        confirmButton.gameObject.SetActive(false);
        cancelButton.gameObject.SetActive(false);
        confirmButton.onClick.AddListener(ConfirmPlacement);
        cancelButton.onClick.AddListener(CancelPlacement);

        // Add pointer down/up listeners to track confirm button interaction
        EventTrigger trigger = confirmButton.gameObject.AddComponent<EventTrigger>();
        var pointerDown = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
        pointerDown.callback.AddListener((data) => { isConfirmButtonPressed = true; });
        trigger.triggers.Add(pointerDown);

        var pointerUp = new EventTrigger.Entry { eventID = EventTriggerType.PointerUp };
        pointerUp.callback.AddListener((data) => { isConfirmButtonPressed = false; });
        trigger.triggers.Add(pointerUp);
    }

    void Update()
    {
        if (GameManager.Instance.isPlacementMode && currentPreview != null && !isConfirmButtonPressed)
        {
            FollowTouch();
            shopButton.interactable = false;
        }
    }

    public void StartPlacement(GameObject prefab)
    {
        shopButton.interactable = false;

        itemPrefab = prefab;
        
        currentPreview = Instantiate(prefab);
        previewRenderer = currentPreview.GetComponent<SpriteRenderer>();
        // Make it semi-transparent
        Color c = previewRenderer.color;
        c.a = 0.5f;
        previewRenderer.color = c;
        GameManager.Instance.isPlacementMode = true;
        confirmButton.gameObject.SetActive(true);
        cancelButton.gameObject.SetActive(true);
    }

    public void StartMove(GameObject target)
    {
        GameManager.Instance.PauseGame();

        shopButton.interactable = false;

        isMoveMode = true;
        panelToMove = target;
        originalPosition = target.transform.position;

        currentPreview = Instantiate(target);
        previewRenderer = currentPreview.GetComponent<SpriteRenderer>();
        // Make it semi-transparent
        Color c = previewRenderer.color;
        c.a = 0.5f;
        previewRenderer.color = c;
        GameManager.Instance.isPlacementMode = true;
        confirmButton.gameObject.SetActive(true);
        cancelButton.gameObject.SetActive(true);

        panelToMove.SetActive(false);
    }

    bool IsTouchOverUI()
    {
        // Check if the input is over a UI element
        if (Input.touchCount > 0)
        {
            return EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId);
        }
        return EventSystem.current.IsPointerOverGameObject();
    }

    void FollowTouch()
    {
        Vector3 worldPos = Vector3.zero;
        bool validInput = false;

        // Handle touch or mouse input
        if (Input.touchCount > 0)
        {
            Touch t = Input.GetTouch(0);
            // Only process touch if not over UI and in Began or Moved phase
            if (!IsTouchOverUI() && (t.phase == TouchPhase.Began || t.phase == TouchPhase.Moved))
            {
                worldPos = Camera.main.ScreenToWorldPoint(t.position);
                validInput = true;
            }
        }
        else if (Input.GetMouseButton(0))
        {
            if (!IsTouchOverUI())
            {
                worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                validInput = true;
            }
        }

        if (validInput)
        {
            worldPos.z = 0;
            // Snap to grid
            worldPos.x = Mathf.Round(worldPos.x);
            worldPos.y = Mathf.Round(worldPos.y);
            currentPreview.transform.position = worldPos;
            // Check valid placement
            if (IsValidPlacement(worldPos))
            {
                previewRenderer.color = validColor;
                confirmButton.interactable = true;
            }
            else
            {
                previewRenderer.color = invalidColor;
                confirmButton.interactable = false;
            }
        }
    }

    void ConfirmPlacement()
    {
        if (!GameManager.Instance.isPlacementMode || currentPreview == null)
            return;

        if (previewRenderer.color != validColor)
            return;

        AudioManager.Instance.PlaySFX("grass4");

        if (isMoveMode)
        {
            //for moving
            GameObject newPanel = Instantiate(panelToMove, currentPreview.transform.position, Quaternion.identity);
            newPanel.SetActive(true);

            Destroy(panelToMove);
            Destroy(currentPreview);
            EndPlacement();

            GameManager.Instance.ResumeGame();

            return;
        }

        //for placing new solar panels
        ShopUI.instance.Pay();
        
        Instantiate(itemPrefab, currentPreview.transform.position, Quaternion.identity);

        Destroy(currentPreview);
        EndPlacement();
    }

    void CancelPlacement()
    {
        if (!GameManager.Instance.isPlacementMode || currentPreview == null)
            return;

        Destroy(currentPreview);

        if (isMoveMode && panelToMove != null)
        {
            //restore if moving
            panelToMove.SetActive(true);
            panelToMove.transform.position = originalPosition;
        }

        EndPlacement();
    }

    void EndPlacement()
    {
        shopButton.interactable = true;
        GameManager.Instance.isPlacementMode = false;
        confirmButton.gameObject.SetActive(false);
        cancelButton.gameObject.SetActive(false);
        isConfirmButtonPressed = false; // Reset flag

        isMoveMode = false;
        panelToMove = null;
    }

    bool IsValidPlacement(Vector3 pos)
    {
        Collider2D hit = Physics2D.OverlapBox(pos, Vector2.one * 0.9f, 0f, gridMask);
        return hit == null;
    }
}