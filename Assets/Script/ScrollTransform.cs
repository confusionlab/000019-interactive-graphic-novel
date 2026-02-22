using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class ScrollBasedTransform : MonoBehaviour
{
    [Header("Camera travel needed for 0→1")]
    [Tooltip("+ = right, – = left; 0 = ignore X")]
    public float horizontalOffset = 0f;
    [Tooltip("+ = up, – = down; 0 = ignore Y")]
    public float verticalOffset   = -5f;

    [Header("Transform Targets")]
    public Vector3 translateBy = Vector3.zero;
    public Vector3 rotateBy    = Vector3.zero;
    public Vector3 scaleTo     = Vector3.one;

    [Header("Easing Curve")]
    [Tooltip("Controls the easing of the transformation (0–1 input)")]
    public AnimationCurve curve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    // ── internals ──
    Vector3 startPos, startScale, startEuler, camStartPos;
    Renderer rend;
    bool triggered;

    void Awake()
    {
        rend        = GetComponent<Renderer>();
        startPos    = transform.localPosition;
        startScale  = transform.localScale;
        startEuler  = transform.localEulerAngles;
    }

    void Update()
    {
        var cam = Camera.main; if (!cam) return;

        if (!triggered)
        {
            if (BoundsTouchesViewport(cam))
            {
                camStartPos = cam.transform.position;
                triggered   = true;
            }
            else return;
        }

        Vector3 d = cam.transform.position - camStartPos;
        float hT = CalcAxisProgress(d.x, horizontalOffset);
        float vT = CalcAxisProgress(d.y, verticalOffset);
        float t  = Mathf.Max(hT, vT);
        if (t <= 0f) return;

        float easedT = curve.Evaluate(t);

        transform.localPosition    = Vector3.Lerp(startPos,    startPos + translateBy,  easedT);
        transform.localEulerAngles = Vector3.Lerp(startEuler,  startEuler + rotateBy,   easedT);
        transform.localScale       = Vector3.Lerp(startScale,  scaleTo,                 easedT);
    }

    float CalcAxisProgress(float delta, float offset)
    {
        if (Mathf.Approximately(offset, 0f)) return 0f;
        if (Mathf.Sign(delta) != Mathf.Sign(offset)) return 0f;
        return Mathf.Clamp01(Mathf.Abs(delta) / Mathf.Abs(offset));
    }

    bool BoundsTouchesViewport(Camera cam)
    {
        Bounds b = rend.bounds;
        Vector3 min = cam.WorldToViewportPoint(b.min);
        Vector3 max = cam.WorldToViewportPoint(b.max);

        return max.z > 0f && max.x >= 0f && min.x <= 1f && max.y >= 0f && min.y <= 1f;
    }
}