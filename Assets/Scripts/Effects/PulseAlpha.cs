using UnityEngine;

// makes a highlight pulse softly while it is shown (the hotspot turns the object on and off)
[RequireComponent(typeof(SpriteRenderer))]
public class PulseAlpha : MonoBehaviour
{
    [SerializeField] private float minAlpha = 0.35f;
    [SerializeField] private float maxAlpha = 1f;
    [SerializeField] private float pulsesPerSecond = 0.8f;

    private SpriteRenderer sr;

    void Awake() => sr = GetComponent<SpriteRenderer>();

    void Update()
    {
        // a sine wave turned into 0..1, then into minAlpha..maxAlpha
        float t = (Mathf.Sin(Time.time * pulsesPerSecond * Mathf.PI * 2f) + 1f) * 0.5f;
        Color c = sr.color;
        c.a = Mathf.Lerp(minAlpha, maxAlpha, t);
        sr.color = c;
    }
}