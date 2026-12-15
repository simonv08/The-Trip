using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class VRTrippyEffect : MonoBehaviour
{
    [Header("Effect Intensity (0 = Sober, 1 = Max)")]
    [Range(0f, 1f)]
    public float effectStrength = 0.8f;
    public float pulseSpeed = 0.8f;

    [Header("Post-Processing Volume")]
    public Volume postProcessVolume;

    [Header("Optional Audio Filters (on Main Camera)")]
    public AudioLowPassFilter lowPassFilter;
    public AudioReverbFilter reverbFilter;

    private ColorAdjustments colorAdjustments;
    private Bloom bloom;
    private Vignette vignette;

    private void Start()
    {
        if (postProcessVolume != null && postProcessVolume.profile != null)
        {
            postProcessVolume.profile.TryGet(out colorAdjustments);
            postProcessVolume.profile.TryGet(out bloom);
            postProcessVolume.profile.TryGet(out vignette);
        }
    }

    private void Update()
    {
        float t = Time.time * pulseSpeed;
        float wave = Mathf.Sin(t) * 0.5f + 0.5f; // Smooth 0 to 1 wave

        // 1. Dreamy color & saturation shifts (zero motion sickness)
        if (colorAdjustments != null)
        {
            colorAdjustments.hueShift.value = Mathf.Sin(t * 0.5f) * 75f * effectStrength;
            colorAdjustments.saturation.value = Mathf.Lerp(0f, 45f, wave * effectStrength);
        }

        // 2. Soft light bleed / glow
        if (bloom != null)
        {
            bloom.intensity.value = Mathf.Lerp(0.5f, 2.5f, wave * effectStrength);
        }

        // 3. Gentle tunnel-vision pulse (actually helps VR comfort)
        if (vignette != null)
        {
            vignette.intensity.value = Mathf.Lerp(0f, 0.35f, wave * effectStrength);
        }

        // 4. Muffled, echoey audio
        if (lowPassFilter != null)
        {
            lowPassFilter.cutoffFrequency = Mathf.Lerp(22000f, 900f, effectStrength);
        }

        if (reverbFilter != null)
        {
            reverbFilter.dryLevel = Mathf.Lerp(0f, -600f, effectStrength);
        }
    }
}