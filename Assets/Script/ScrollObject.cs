using UnityEngine;
using UnityEngine.InputSystem;

public class DragMove2D : MonoBehaviour
{
    public enum MoveDirection { Horizontal, Vertical, Both }
    [Header("Movement Axis")]
    public MoveDirection moveDirection = MoveDirection.Horizontal;

    [Header("Physics")]
    public float friction = 3f;
    public float stopVelocity = 0.2f;

    [Header("Spring (After Release)")]
    public float springStiffness = 240f;
    public float springDamping = 26f;

    [Header("Rubber Band Visual (While Dragging)")]
    public float maxRubberDistance = 1f;
    public float rubberResistance = 0.55f;

    [Header("Movement Bounds")]
    public float minX = -5f;
    public float maxX = 5f;
    public float minY = -3f;
    public float maxY = 3f;

    private Vector2 rawPos;
    private Vector2 targetPos;
    private Vector2 velocity;

    private Vector2 lastPointerPos;
    private bool dragging;
    private Camera cam;

    void Start()
    {
        cam = Camera.main;
        rawPos = targetPos = transform.position;
    }

    void Update()
    {
        bool touchActive = Touchscreen.current?.primaryTouch.press.isPressed ?? false;
        bool mouseActive = Mouse.current?.leftButton.isPressed ?? false;
        bool inputDown = touchActive || mouseActive;

        if (inputDown)
        {
            Vector2 inputPos = touchActive
                ? Touchscreen.current.primaryTouch.position.ReadValue()
                : Mouse.current.position.ReadValue();

            if (!dragging)
            {
                dragging = true;
                lastPointerPos = inputPos;
                velocity = Vector2.zero;
            }
            else
            {
                Vector3 worldLast = cam.ScreenToWorldPoint(new Vector3(lastPointerPos.x, lastPointerPos.y, cam.nearClipPlane));
                Vector3 worldNow = cam.ScreenToWorldPoint(new Vector3(inputPos.x, inputPos.y, cam.nearClipPlane));
                Vector3 deltaWorld = worldNow - worldLast;

                if (moveDirection == MoveDirection.Horizontal || moveDirection == MoveDirection.Both)
                {
                    rawPos.x += deltaWorld.x;
                    velocity.x = deltaWorld.x / Mathf.Max(Time.deltaTime, 0.0001f);
                }
                if (moveDirection == MoveDirection.Vertical || moveDirection == MoveDirection.Both)
                {
                    rawPos.y += deltaWorld.y;
                    velocity.y = deltaWorld.y / Mathf.Max(Time.deltaTime, 0.0001f);
                }

                lastPointerPos = inputPos;
            }

            targetPos = GetRubberVisual(rawPos);
        }
        else
        {
            if (dragging) dragging = false;

            ApplySpringAndFriction(ref rawPos.x, ref velocity.x, minX, maxX);
            ApplySpringAndFriction(ref rawPos.y, ref velocity.y, minY, maxY);

            targetPos = GetRubberVisual(rawPos);
        }

        transform.position = new Vector3(
            (moveDirection == MoveDirection.Vertical) ? transform.position.x : targetPos.x,
            (moveDirection == MoveDirection.Horizontal) ? transform.position.y : targetPos.y,
            transform.position.z
        );
    }

    private void ApplySpringAndFriction(ref float pos, ref float vel, float min, float max)
    {
        if (pos < min)
        {
            float spring = -springStiffness * (pos - min);
            float damper = -springDamping * vel;
            vel += (spring + damper) * Time.deltaTime;
        }
        else if (pos > max)
        {
            float spring = -springStiffness * (pos - max);
            float damper = -springDamping * vel;
            vel += (spring + damper) * Time.deltaTime;
        }

        if (Mathf.Abs(vel) > stopVelocity)
        {
            pos += vel * Time.deltaTime;
            bool inBounds = pos >= min && pos <= max;
            bool returning =
                (pos < min && vel > 0f) ||
                (pos > max && vel < 0f);

            if (inBounds || returning)
                vel *= Mathf.Exp(-friction * Time.deltaTime);
        }
        else
        {
            vel = 0f;
        }
    }

    private Vector2 GetRubberVisual(Vector2 raw)
    {
        return new Vector2(
            RubberAxis(raw.x, minX, maxX),
            RubberAxis(raw.y, minY, maxY)
        );
    }

    private float RubberAxis(float value, float min, float max)
    {
        if (value < min)
            return min + RubberDelta(value - min, maxRubberDistance, rubberResistance);
        else if (value > max)
            return max + RubberDelta(value - max, maxRubberDistance, rubberResistance);
        else
            return value;
    }

    private float RubberDelta(float delta, float max, float resistance)
    {
        float absX = Mathf.Abs(delta);
        float rubber = (absX * max * resistance) / (absX * resistance + max);
        return Mathf.Sign(delta) * rubber;
    }
}
