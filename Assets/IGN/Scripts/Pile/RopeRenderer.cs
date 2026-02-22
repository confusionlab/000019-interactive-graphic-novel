using UnityEngine;

public class RopeRenderer : MonoBehaviour
{
    public Transform nail;       // top point
    public Transform danglingObj; // bottom point
    private LineRenderer lr;

    void Awake()
    {
        lr = GetComponent<LineRenderer>();
        lr.positionCount = 2;
    }

    void LateUpdate()
    {
        lr.SetPosition(0, nail.position);
        lr.SetPosition(1, danglingObj.position);
    }
}
