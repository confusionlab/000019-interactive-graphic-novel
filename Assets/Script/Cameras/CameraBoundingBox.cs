using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraPhysicsBorder : MonoBehaviour
{
    public float thickness = 0.5f;
    private Camera cam;
    private GameObject[] borders = new GameObject[4]; // Left, Right, Bottom, Top
    private Vector3 lastCamPos;
    private float lastCamSize;
    private float lastCamAspect;

    void Awake()
    {
        cam = GetComponent<Camera>();
        CreateBorders();
        UpdateBorders();
        CacheCameraState();
    }

    void Update()
    {
        if (CameraChanged())
        {
            UpdateBorders();
            CacheCameraState();
        }
    }

    void CreateBorders()
    {
        for (int i = 0; i < 4; i++)
        {
            borders[i] = new GameObject("Border_" + i);
            borders[i].transform.parent = transform;

            BoxCollider2D col = borders[i].AddComponent<BoxCollider2D>();
            Rigidbody2D rb = borders[i].AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Static;
        }
    }

    void UpdateBorders()
    {
        Vector2 bottomLeft = cam.ViewportToWorldPoint(new Vector3(0, 0, cam.nearClipPlane));
        Vector2 topRight   = cam.ViewportToWorldPoint(new Vector3(1, 1, cam.nearClipPlane));

        float width  = topRight.x - bottomLeft.x;
        float height = topRight.y - bottomLeft.y;

        // Left
        borders[0].transform.position = new Vector2(bottomLeft.x - thickness / 2, 0);
        borders[0].GetComponent<BoxCollider2D>().size = new Vector2(thickness, height + thickness * 2);

        // Right
        borders[1].transform.position = new Vector2(topRight.x + thickness / 2, 0);
        borders[1].GetComponent<BoxCollider2D>().size = new Vector2(thickness, height + thickness * 2);

        // Bottom
        borders[2].transform.position = new Vector2(0, bottomLeft.y - thickness / 2);
        borders[2].GetComponent<BoxCollider2D>().size = new Vector2(width + thickness * 2, thickness);

        // Top
        borders[3].transform.position = new Vector2(0, topRight.y + thickness / 2);
        borders[3].GetComponent<BoxCollider2D>().size = new Vector2(width + thickness * 2, thickness);
    }

    bool CameraChanged()
    {
        return transform.position != lastCamPos ||
               cam.orthographicSize != lastCamSize ||
               cam.aspect != lastCamAspect;
    }

    void CacheCameraState()
    {
        lastCamPos = transform.position;
        lastCamSize = cam.orthographicSize;
        lastCamAspect = cam.aspect;
    }
}
