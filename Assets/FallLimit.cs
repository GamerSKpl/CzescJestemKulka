using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class FallLimit : MonoBehaviour
{
    [Tooltip("Poniżej tej wysokości kulka wraca na start.")]
    public float minY = -8f;

    private Rigidbody2D rb;
    private Vector2 startPosition;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        startPosition = rb.position;
    }

    void FixedUpdate()
    {
        if (rb.position.y >= minY) return;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.position = startPosition;
        transform.position = new Vector3(startPosition.x, startPosition.y, transform.position.z);
    }
}
