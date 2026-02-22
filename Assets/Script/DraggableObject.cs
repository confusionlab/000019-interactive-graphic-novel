using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Collider2D))]
public class Draggable2D_NewInput : MonoBehaviour
{
    public float smoothness = 10f;

    private bool isDragging;
    private Vector3 offset;
    private Camera cam;
    private Vector3 targetPos;

    void Start()
    {
        cam = Camera.main;
        targetPos = transform.position;
    }

    void Update()
    {
        HandleMouse();
        HandleTouch();

        // Smooth movement
        transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * smoothness);
    }

    void HandleMouse()
    {
        if (Mouse.current == null) return;

        // Start Drag
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector3 worldPos = GetWorldPos(Mouse.current.position.ReadValue());
            Collider2D hit = Physics2D.OverlapPoint(worldPos);
            if (hit != null && hit.transform == transform)
            {
                isDragging = true;
                DragManager.IsDraggingObject = true; // ✅ Flag set
                offset = transform.position - worldPos;
            }
        }

        // End Drag
        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            isDragging = false;
            DragManager.IsDraggingObject = false; // ✅ Flag cleared
        }

        // Dragging
        if (isDragging)
        {
            Vector3 worldPos = GetWorldPos(Mouse.current.position.ReadValue());
            targetPos = new Vector3(worldPos.x + offset.x, worldPos.y + offset.y, transform.position.z);
        }
    }

    void HandleTouch()
    {
        if (Touchscreen.current == null || Touchscreen.current.touches.Count == 0) return;
        var touch = Touchscreen.current.touches[0];

        // Start Drag
        if (touch.press.wasPressedThisFrame)
        {
            Vector3 worldPos = GetWorldPos(touch.position.ReadValue());
            Collider2D hit = Physics2D.OverlapPoint(worldPos);
            if (hit != null && hit.transform == transform)
            {
                isDragging = true;
                DragManager.IsDraggingObject = true; // ✅ Flag set
                offset = transform.position - worldPos;
            }
        }

        // End Drag
        if (touch.press.wasReleasedThisFrame)
        {
            isDragging = false;
            DragManager.IsDraggingObject = false; // ✅ Flag cleared
        }

        // Dragging
        if (isDragging)
        {
            Vector3 worldPos = GetWorldPos(touch.position.ReadValue());
            targetPos = new Vector3(worldPos.x + offset.x, worldPos.y + offset.y, transform.position.z);
        }
    }

    Vector3 GetWorldPos(Vector2 screenPos)
    {
        if (cam == null) cam = Camera.main;
        Vector3 pos = new Vector3(screenPos.x, screenPos.y, -cam.transform.position.z);
        return cam.ScreenToWorldPoint(pos);
    }
}
