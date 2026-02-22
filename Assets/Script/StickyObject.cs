using UnityEngine;
using UnityEngine.Serialization;

public class StickyObject : MonoBehaviour
{
    public enum Axis { Vertical, Horizontal }
    [Tooltip("Which axis to apply the sticky logic on")] public Axis axis = Axis.Vertical;

    [FormerlySerializedAs("maxOffsetDown")] public float maxOffset = 5f; // was maxOffsetDown
    public float transitionRange = 4f; // distance over which to smooth engage/disengage of sticky effect
    [Range(0f, 100f)]
    [Tooltip("Vertical: 0=top, 50=center, 100=bottom. Horizontal: 0=left, 50=center, 100=right.")]
    public float centerPosition = 50f; // 0=top/left touch, 50=centered, 100=bottom/right touch

    private Camera cam;
    private Vector3 originalPos;
    private Vector3 modifiedOriginalPos;
    private float halfHeight;
    private float halfWidth;

    void Start()
    {
        cam = Camera.main;
        // Capture the first-frame position only
        originalPos = transform.position;
        // Initialize; will be updated every frame
        modifiedOriginalPos = originalPos;

        // Get half size of object in world units
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            halfHeight = sr.bounds.size.y / 2f;
            halfWidth = sr.bounds.size.x / 2f;
        }
        else
        {
            halfHeight = 0f;
            halfWidth = 0f;
        }
    }

    void LateUpdate()
    {
        float camCoord = axis == Axis.Vertical ? cam.transform.position.y : cam.transform.position.x;
        
        // Compute viewport alignment offset (used below and at the end)
        float camHalfExtent = axis == Axis.Vertical ? cam.orthographicSize : cam.orthographicSize * cam.aspect; // camera half-extent in world units (orthographic)
        float objectHalfExtent = axis == Axis.Vertical ? halfHeight : halfWidth;
        float centerT = Mathf.Clamp01(centerPosition / 100f);
        float alignmentT = axis == Axis.Vertical ? (1f - 2f * centerT) : (2f * centerT - 1f); // map 0..1 to +1..-1 (vertical) or -1..+1 (horizontal)
        float alignOffset = (camHalfExtent - objectHalfExtent) * alignmentT;

        // Recompute modifiedOriginalPos every frame based on axis and transitionRange,
        // and offset it by the alignment offset in the opposite direction
        if (axis == Axis.Vertical)
            modifiedOriginalPos = originalPos + new Vector3(0f, transitionRange / 2f - alignOffset, 0f);
        else
            modifiedOriginalPos = originalPos + new Vector3(transitionRange / 2f - alignOffset, 0f, 0f);

        // Limits along the chosen axis
        float originalCoord = axis == Axis.Vertical ? modifiedOriginalPos.y : modifiedOriginalPos.x;
        float topLimit = originalCoord;
        float bottomLimit = originalCoord - maxOffset;

        float targetCoord;

        // If camera has moved past the original position (scrolling down/left)
        if (camCoord < originalCoord && camCoord > bottomLimit)
        {
            // Keep object centered on the camera along the chosen axis
            float followTarget = camCoord;

            // Strict unit-speed-capped spatial easing on both edges.
            // Engage (near top): slope transitions 0-><=1 without exceeding 1.
            float r = Mathf.Max(0.001f, transitionRange);

            // Start from the raw follow
            float v = followTarget;

            // Top/Left edge easing (distance below top/left)
            float dTop = Mathf.Max(0f, topLimit - v);
            if (dTop > 0f && dTop < r)
            {
                // v = top - d^2/(d+r) ensures dv/dv_raw <= 1 and starts at slope 0
                v = topLimit - (dTop * dTop) / (dTop + r) - transitionRange / 2f;
            }

            // Bottom/Right edge easing (distance above bottom/right)
            float dBottom = Mathf.Max(0f, v - bottomLimit);
            if (dBottom > 0f && dBottom < r)
            {
                // v = bottom + d^2/(d+r) ensures dv/dv_in <= 1 and ends at slope 0
                v = bottomLimit + (dBottom * dBottom) / (dBottom + r) + transitionRange / 2f;
            }

            targetCoord = v;
        }
        else if (camCoord > originalCoord)
        {
            // Camera above/right of object, keep original position offset by transition
            targetCoord = originalCoord - transitionRange / 2f;
        }
        else
        {
            // Camera below/left of object, keep original position - maxOffset offset by transition
            targetCoord = bottomLimit + transitionRange / 2f;
        }

        // Apply viewport alignment offset at the very end (does not alter inner sticky logic)
        targetCoord += alignOffset;

        Vector3 pos = transform.position;
        if (axis == Axis.Vertical)
        {
            pos.y = targetCoord;
        }
        else
        {
            pos.x = targetCoord;
        }
        transform.position = pos;
    }
}
