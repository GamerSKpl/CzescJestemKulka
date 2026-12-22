using UnityEngine;

public class Crystal : MonoBehaviour
{
    public int points = 1;

    private Vector3 startPosition;
    private bool collected;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        // Delikatne unoszenie się
        transform.position = startPosition + Vector3.up * Mathf.Sin(Time.time * 3f + startPosition.x) * 0.1f;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || !other.CompareTag("Player") || ScoreManager.Instance == null) return;
        collected = true;
        ScoreManager.Instance.AddPoints(points);
        Destroy(gameObject);
    }
}
