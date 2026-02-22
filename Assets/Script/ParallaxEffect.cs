using UnityEngine;

public class ParallaxEffect : MonoBehaviour
{
    public enum Axis
    {
        Horizontal,
        Vertical,
        Both
    }

    [Header("Parallax Settings")]
    [SerializeField] private Axis axis = Axis.Both; // Axis dropdown

    [Range(0f, 3f)]
    [SerializeField] private float speedFactor = 1f; // 1 = no parallax, 0 = same distance as camera (same direction), >1 = opposite direction

    private Vector3 initialObjectPosition;
    private Vector3 cameraStartPosition;
    private bool isParallaxActive;

    private void Start()
    {
        initialObjectPosition = transform.position;
        cameraStartPosition = Camera.main.transform.position;
        isParallaxActive = false;
    }

    private void LateUpdate()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        bool isInView = IsObjectInCameraView(cam);
        if (!isInView)
        {
            // Pause parallax when out of view; re-baseline next time it enters
            isParallaxActive = false;
            return;
        }

        if (!isParallaxActive)
        {
            // Re-baseline when (re)entering the view to avoid jumps
            initialObjectPosition = transform.position;
            cameraStartPosition = cam.transform.position;
            isParallaxActive = true;
        }

        // Camera movement since (re)entering view
        Vector3 cameraDelta = cam.transform.position - cameraStartPosition;

        // Factor mapping: 1 => no move, 0 => same direction & distance as camera, >1 => opposite direction
        float mapped = 1f - speedFactor; // 1->0, 0->1, >1 -> negative
        Vector3 parallaxOffset = cameraDelta * mapped;

        Vector3 newPosition = initialObjectPosition;

        switch (axis)
        {
            case Axis.Horizontal:
                newPosition.x = initialObjectPosition.x + parallaxOffset.x;
                break;
            case Axis.Vertical:
                newPosition.y = initialObjectPosition.y + parallaxOffset.y;
                break;
            case Axis.Both:
                newPosition.x = initialObjectPosition.x + parallaxOffset.x;
                newPosition.y = initialObjectPosition.y + parallaxOffset.y;
                break;
        }

        // Keep original Z to avoid depth drift in 2D
        newPosition.z = initialObjectPosition.z;

        transform.position = newPosition;
    }

    private bool IsObjectInCameraView(Camera cam)
    {
        if (cam.orthographic)
        {
            float camHeight = cam.orthographicSize * 2f;
            float camWidth = camHeight * cam.aspect;
            Vector3 camPos = cam.transform.position;

            Rect cameraRect = new Rect(
                camPos.x - camWidth * 0.5f,
                camPos.y - camHeight * 0.5f,
                camWidth,
                camHeight
            );

            // Try Renderer bounds first (e.g., SpriteRenderer)
            Renderer rend = GetComponent<Renderer>();
            if (rend != null)
            {
                Bounds b = rend.bounds;
                Rect objectRect = new Rect(b.min.x, b.min.y, b.size.x, b.size.y);
                return cameraRect.Overlaps(objectRect, true);
            }

            // Fallback to Collider2D bounds
            Collider2D col2D = GetComponent<Collider2D>();
            if (col2D != null)
            {
                Bounds b = col2D.bounds;
                Rect objectRect = new Rect(b.min.x, b.min.y, b.size.x, b.size.y);
                return cameraRect.Overlaps(objectRect, true);
            }

            // Fallback to point test at transform position
            return cameraRect.Contains(new Vector2(transform.position.x, transform.position.y));
        }
        else
        {
            // Perspective fallback: use viewport point check on Renderer bounds center
            Renderer rend = GetComponent<Renderer>();
            Vector3 worldPoint = rend != null ? rend.bounds.center : transform.position;
            Vector3 vp = cam.WorldToViewportPoint(worldPoint);
            return vp.z > 0f && vp.x >= 0f && vp.x <= 1f && vp.y >= 0f && vp.y <= 1f;
        }
    }
}
