using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Splines;
using Unity.Mathematics;

public class SplineCamera : MonoBehaviour
{
    [Tooltip("Assign your SplineContainer GameObject")]
    public SplineContainer spline;
    public float zOffset = -10f;

    [Header("Physics")]
    public float friction = 3f; //2.2f
    public float stopVelocity = 0.2f; //0.05f

    [Header("Spring (After Release)")]
    public float springStiffness = 240f; //170f
    public float springDamping = 26f;

    [Header("Rubber Band Visual (While Dragging)")]
    public float maxRubberDistance = 100f;
    public float rubberResistance = 0.55f;

    private float totalLength;
    private float rawDistance;     // internal value (unbounded)
    private float targetDistance;  // display position (rubber-banded if dragging)
    private float velocity;

    private Vector2 lastPointerPos;
    private bool dragging;

    private Camera cam;

    void Start()
    {
        cam = Camera.main;
        if (spline == null || cam == null) return;

        totalLength = SplineUtility.CalculateLength(
            spline.Spline,
            spline.transform.localToWorldMatrix
        );
        rawDistance = targetDistance = 0f;
    }

    void Update()
    {
        if (spline == null || cam == null) return;

        bool touchActive = Touchscreen.current?.primaryTouch.press.isPressed ?? false;
        bool mouseActive = Mouse.current?.leftButton.isPressed ?? false;
        bool inputDown = touchActive || mouseActive;

        if (DragManager.IsDraggingObject)
        {
            if (dragging) dragging = false;
            velocity = 0f;
            return;
        }

        if (inputDown)
        {
            Vector2 inputPos = touchActive
                ? Touchscreen.current.primaryTouch.position.ReadValue()
                : Mouse.current.position.ReadValue();

            if (!dragging)
            {
                dragging = true;
                lastPointerPos = inputPos;
                velocity = 0f;
            }
            else
            {
                Vector3 worldLast = cam.ScreenToWorldPoint(new Vector3(lastPointerPos.x, lastPointerPos.y, cam.nearClipPlane));
                Vector3 worldNow = cam.ScreenToWorldPoint(new Vector3(inputPos.x, inputPos.y, cam.nearClipPlane));
                Vector3 deltaWorld = worldNow - worldLast;

                float tNorm = Mathf.Clamp01(rawDistance / totalLength);
                float3 tangentF3 = SplineUtility.EvaluateTangent(spline.Spline, tNorm);
                Vector3 tangent = new Vector3(tangentF3.x, tangentF3.y, tangentF3.z).normalized;

                float delta = Vector3.Dot(deltaWorld, tangent);
                rawDistance -= delta;

                velocity = -delta / Mathf.Max(Time.deltaTime, 0.0001f);
                lastPointerPos = inputPos;
            }

            // During drag — rubber band visual only
            targetDistance = GetRubberVisual(rawDistance);
        }
        else
        {
            if (dragging)
                dragging = false;

            // After release — inertia + spring
            if (rawDistance < 0f)
            {
                float spring = -springStiffness * rawDistance;
                float damper = -springDamping * velocity;
                velocity += (spring + damper) * Time.deltaTime;
            }
            else if (rawDistance > totalLength)
            {
                float spring = -springStiffness * (rawDistance - totalLength);
                float damper = -springDamping * velocity;
                velocity += (spring + damper) * Time.deltaTime;
            }

            if (Mathf.Abs(velocity) > stopVelocity)
            {
                rawDistance += velocity * Time.deltaTime;

                // Apply friction only when inside bounds or returning
                bool inBounds = rawDistance >= 0f && rawDistance <= totalLength;
                bool returning =
                    (rawDistance < 0f && velocity > 0f) ||
                    (rawDistance > totalLength && velocity < 0f);

                if (inBounds || returning)
                    velocity *= Mathf.Exp(-friction * Time.deltaTime);
            }
            else
            {
                velocity = 0f;
            }

            // Update visible position
            targetDistance = GetRubberVisual(rawDistance);
        }

        UpdateCameraPosition(targetDistance);
    }

    private float GetRubberVisual(float distance)
    {
        if (distance < 0f)
        {
            return RubberDelta(distance, maxRubberDistance, rubberResistance);
        }
        else if (distance > totalLength)
        {
            return totalLength + RubberDelta(distance - totalLength, maxRubberDistance, rubberResistance);
        }
        else
        {
            return distance;
        }
    }

    private float RubberDelta(float x, float max, float resistance)
    {
        float absX = Mathf.Abs(x);
        float rubber = (absX * max * resistance) / (absX * resistance + max);
        return Mathf.Sign(x) * rubber;
    }

    private void UpdateCameraPosition(float distance)
    {
        Vector3 finalPosition;

        if (distance >= 0f && distance <= totalLength)
        {
            float t = Mathf.Clamp01(distance / totalLength);
            float3 pos = SplineUtility.EvaluatePosition(spline.Spline, t);
            finalPosition = new Vector3(pos.x, pos.y, pos.z + zOffset);
        }
        else
        {
            float overshoot;
            float3 splinePos;
            float3 tangentF3;

            if (distance < 0f)
            {
                overshoot = -distance;
                splinePos = SplineUtility.EvaluatePosition(spline.Spline, 0f);
                tangentF3 = -SplineUtility.EvaluateTangent(spline.Spline, 0f);
            }
            else
            {
                overshoot = distance - totalLength;
                splinePos = SplineUtility.EvaluatePosition(spline.Spline, 1f);
                tangentF3 = SplineUtility.EvaluateTangent(spline.Spline, 1f);
            }

            Vector3 tangent = new Vector3(tangentF3.x, tangentF3.y, tangentF3.z).normalized;
            Vector3 basePos = new Vector3(splinePos.x, splinePos.y, splinePos.z);

            finalPosition = basePos + tangent * overshoot + Vector3.forward * zOffset;
        }

        transform.position = finalPosition;
    }
}