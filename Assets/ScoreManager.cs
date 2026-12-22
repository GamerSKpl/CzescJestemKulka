using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [Tooltip("Własny dźwięk (opcjonalnie). Puste = wbudowany dzwoneczek.")]
    public AudioClip pickupSound;

    public int Score { get; private set; }

    private AudioSource source;
    private GUIStyle style;

    void Awake()
    {
        Instance = this;
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        if (pickupSound == null) pickupSound = CreateChime();
    }

    public void AddPoints(int points)
    {
        Score += points;
        source.PlayOneShot(pickupSound);
    }

    // Krótki, dwutonowy "dzwoneczek" generowany w kodzie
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

void OnGUI()
    {
        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label);
            style.fontStyle = FontStyle.Bold;
            style.normal.textColor = Color.white;
        }
        int size = Mathf.Max(18, Screen.height / 20);
        float line = size * 1.4f;
        style.fontSize = size;
        GUI.Label(new Rect(20, 10, 600, line), "Punkty: " + Score, style);
        style.fontSize = Mathf.RoundToInt(size * 0.6f);
        GUI.Label(new Rect(20, 10 + line, 600, line), "Zbierz 9 punktów", style);
    }
}
