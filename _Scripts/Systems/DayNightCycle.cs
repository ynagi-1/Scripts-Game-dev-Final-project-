using UnityEngine;
using UnityEngine.Rendering.Universal;

public class DayNightCycle : MonoBehaviour
{
    [Header("Light Reference")]
    public Light2D globalLight;          // Leave empty to auto-find Global Light 2D in scene

    [Header("Cycle")]
    [Tooltip("Full day cycle duration in seconds (recommended 60-120)")]
    public float cycleDuration = 90f;

    [Range(0f, 1f)]
    [Tooltip("Start time: 0=midnight 0.25=sunrise 0.5=noon 0.75=sunset")]
    public float startTime = 0.25f;

    [Header("Light Colors")]
    public Color dawnColor  = new Color(0.95f, 0.70f, 0.65f);  // Dawn - soft pink
    public Color dayColor   = new Color(1.00f, 1.00f, 1.00f);  // Day - pure white (no tint)
    public Color duskColor  = new Color(0.95f, 0.55f, 0.40f);  // Dusk - sunset orange
    public Color nightColor = new Color(0.20f, 0.28f, 0.50f);  // Night - deep blue
    [Header("Light Intensity")]
    public float dayIntensity   = 1.0f;
    public float nightIntensity = 0.35f;

    [Header("Background (optional)")]
    [Tooltip("Drag Main Camera here - background color changes over time to simulate skybox swap")]
    public Camera backgroundCamera;
    [Range(0f, 1f)]
    public float backgroundTintStrength = 0.4f;

    [Header("Debug")]
    [Range(0f, 1f)]
    public float currentTime;   // Current cycle progress

    void Start()
    {
        currentTime = startTime;

        if (globalLight == null)
        {
            var lights = FindObjectsByType<Light2D>(FindObjectsSortMode.None);
            foreach (var l in lights)
            {
                if (l.lightType == Light2D.LightType.Global)
                {
                    globalLight = l;
                    break;
                }
            }
        }

        if (backgroundCamera == null) backgroundCamera = Camera.main;

        ApplyLight();
    }

    void Update()
    {
        currentTime += Time.deltaTime / cycleDuration;
        if (currentTime >= 1f) currentTime -= 1f;
        ApplyLight();
    }

    void ApplyLight()
    {
        if (globalLight == null) return;

        Color c;
        float intensity;

        if (currentTime < 0.25f)        // night -> dawn
        {
            float t = currentTime / 0.25f;
            c = Color.Lerp(nightColor, dawnColor, t);
            intensity = Mathf.Lerp(nightIntensity, dayIntensity, t);
        }
        else if (currentTime < 0.5f)    // dawn -> day
        {
            float t = (currentTime - 0.25f) / 0.25f;
            c = Color.Lerp(dawnColor, dayColor, t);
            intensity = dayIntensity;
        }
        else if (currentTime < 0.75f)   // day -> dusk
        {
            float t = (currentTime - 0.5f) / 0.25f;
            c = Color.Lerp(dayColor, duskColor, t);
            intensity = Mathf.Lerp(dayIntensity, nightIntensity, t);
        }
        else                            // dusk -> night
        {
            float t = (currentTime - 0.75f) / 0.25f;
            c = Color.Lerp(duskColor, nightColor, t);
            intensity = nightIntensity;
        }

        globalLight.color = c;
        globalLight.intensity = intensity;

        if (backgroundCamera != null)
            backgroundCamera.backgroundColor = c * backgroundTintStrength;
    }
}