using UnityEngine;

// Powoli przesuwa chmurę względem kamery i zawija ją na drugą stronę
public class CloudDrift : MonoBehaviour
{
    public float speed = 0.2f;
    public float limit = 14f;

    void Update()
    {
        Vector3 p = transform.localPosition;
        p.x += speed * Time.deltaTime;
        if (p.x > limit) p.x = -limit;
        transform.localPosition = p;
    }
}
