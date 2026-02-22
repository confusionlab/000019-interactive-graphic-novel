using UnityEngine;

public class EnableSimulationBelowX : MonoBehaviour
{
    public float xThreshold = 0f;
    private Rigidbody2D rb;
    private Vector3 previousPosition;
    private Vector2 calculatedVelocity;
    private bool hasCalculatedVelocity = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.constraints = RigidbodyConstraints2D.None;
        previousPosition = transform.position;
    }

    void Update()
    {
        // Calculate velocity every frame when simulation is off
        if (!rb.simulated)
        {
            Vector3 currentPosition = transform.position;
            calculatedVelocity = (currentPosition - previousPosition) / Time.deltaTime;
            previousPosition = currentPosition;
            hasCalculatedVelocity = true;
        }

        if (transform.position.x < xThreshold && !rb.simulated)
        {
            rb.simulated = true;
            
            // Apply the calculated velocity on the first frame after enabling simulation
            if (hasCalculatedVelocity)
            {
                Vector2 velocity = calculatedVelocity * 0.4f;
                velocity.x = Mathf.Clamp(velocity.x, -10f, 0f);
                velocity.y = Mathf.Clamp(velocity.y, -10f, 0f);
                rb.linearVelocity = velocity;
            }
            
            // If this object has a parent, remove it while preserving world position
            if (transform.parent != null)
            {
                Vector3 worldPosition = transform.position;
                transform.SetParent(null);
                transform.position = worldPosition;
            }
        }
    }
}
