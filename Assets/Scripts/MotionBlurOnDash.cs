using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class MotionBlurOnDash : MonoBehaviour
{
    private Volume volume;
    private MotionBlur motionBlur;

    [Header("Settings")]
    public float dashBlurDuration = 1.1f;
    public float blurIntensity = 1.2f;

    private float timer;
    private bool active;

    void Start()
    {
        volume = FindObjectOfType<Volume>();
        volume.profile.TryGet(out motionBlur);
        if (motionBlur != null)
            motionBlur.active = false;
    }

    void Update()
    {
        if (!active) return;

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            motionBlur.active = false;
            active = false;
        }
    }

    public void TriggerDashBlur()
    {
        if (motionBlur == null) return;

        // Stronger tunnel‑vision style settings
        motionBlur.quality.value = MotionBlurQuality.High;
        motionBlur.intensity.value = 1.2f;       // Higher intensity
        motionBlur.clamp.value = 2.0f;           // Allow more streaking
        motionBlur.active = true;

        timer = dashBlurDuration;
        active = true;
    }
}