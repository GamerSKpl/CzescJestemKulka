using UnityEngine;

public class CoolMode : MonoBehaviour
{
    public float doubleTapTime = 0.3f;
    public Material coolMaterial;
    public GameObject accessories;
    public AudioSource music;

    private SpriteRenderer ball;
    private Material normalMaterial;
    private Color normalColor;
    private float lastTap = -10f;
    private bool active;

    void Awake()
    {
        ball = GetComponent<SpriteRenderer>();
        accessories.SetActive(false);
    }

    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.LeftControl) && !Input.GetKeyDown(KeyCode.RightControl)) return;

        if (Time.unscaledTime - lastTap <= doubleTapTime)
        {
            lastTap = -10f;
            SetCool(!active);
        }
        else lastTap = Time.unscaledTime;
    }

    void LateUpdate()
    {
        // Okulary i wąsik zostają prosto, gdy kulka się toczy
        if (active) accessories.transform.rotation = Quaternion.identity;
    }

    private void SetCool(bool on)
    {
        active = on;
        if (on)
        {
            normalMaterial = ball.sharedMaterial;
            normalColor = ball.color;
            ball.sharedMaterial = coolMaterial;
            ball.color = Color.white;
            music.Play();
        }
        else
        {
            ball.sharedMaterial = normalMaterial;
            ball.color = normalColor;
            music.Stop();
        }
        accessories.SetActive(on);
    }
}
