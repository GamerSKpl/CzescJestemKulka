using UnityEngine;

public class Crystal : MonoBehaviour
{
    public int points = 1;
    public AudioClip pickupSound;
    public Sprite[] frames;
    public float framesPerSecond = 8f;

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

        // Animacja połysku
        if (frames != null && frames.Length > 0)
            GetComponent<SpriteRenderer>().sprite = frames[(int)(Time.time * framesPerSecond) % frames.Length];
    }

void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || !other.CompareTag("Player")) return;
        collected = true;
        BallController ball = other.GetComponentInParent<BallController>();
        if (ball != null) ball.AddPoints(points);
        PlaySound();
        Destroy(gameObject);
    }

    // Osobny obiekt, żeby dźwięk nie urwał się po zniknięciu kryształu
    private void PlaySound()
    {
        AudioClip clip = pickupSound != null ? pickupSound : CreateChime();
        GameObject player = new GameObject("CrystalSound");
        player.AddComponent<AudioSource>().PlayOneShot(clip);
        Destroy(player, clip.length);
    }

    private static AudioClip CreateChime()
    {
        const int rate = 44100;
        float[] data = new float[rate / 4];
        for (int i = 0; i < data.Length; i++)
        {
            float t = (float)i / rate;
            float freq = t < 0.07f ? 988f : 1319f;
            data[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * Mathf.Exp(-12f * t) * 0.5f;
        }
        AudioClip clip = AudioClip.Create("Chime", data.Length, 1, rate, false);
        clip.SetData(data, 0);
        return clip;
    }
}
