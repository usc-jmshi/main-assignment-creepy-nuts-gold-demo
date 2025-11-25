using UnityEngine;

public class FogEffector : CollectibleEffector
{
    public float depleteRate;
    private float depleteSpeed = 0;
    public Material fogMat;
    public float maxVisualDist = 100;
    public float minVisualDist = 10;
    public float maxFogDensity = 0.4f;
    public float minFogDensity = 0.1f;

    [Range(0.5f, 1.0f)]
    public float fogHPThreshold = 0.6f;
    public bool hasFog = false;
    public bool startTransition = false;
    public float transitionTime = 1;

    private float timer = 0;
    public override void OnEffect()
    {
        CollectibleManager.Instance.health -= depleteSpeed * Time.deltaTime;
        if(CollectibleManager.Instance.health < 0)
        {
            CollectibleManager.Instance.health = 0;
        }

        UpdateFog();
    }

    public void Start()
    {
        fogMat.SetFloat("_DensityMultiplier", 0);
        fogMat.SetFloat("_End", 100000);
    }

    private void UpdateFog()
    {
        float percent = CollectibleManager.Instance.health / CollectibleManager.Instance.maxHP;

        if(percent <= fogHPThreshold)
        {
            if (!hasFog)
            {
                hasFog = true;
                startTransition = true;
                timer = 0;
            }
            

            if(startTransition && timer <= transitionTime)
            {
                fogMat.SetFloat("_DensityMultiplier", Mathf.Lerp(0, minFogDensity, timer / transitionTime));
                fogMat.SetFloat("_End", Mathf.Lerp(100000, maxVisualDist, timer / transitionTime));
                timer += Time.deltaTime;
            }
            else
            {
                startTransition = false;
                fogMat.SetFloat("_DensityMultiplier", Mathf.Lerp(maxFogDensity, minFogDensity, percent));
                fogMat.SetFloat("_End", Mathf.Lerp(minVisualDist, maxVisualDist, percent));
            }
        }
        else
        {
            if (hasFog)
            {
                hasFog = false;
                startTransition = true;
                timer = 0;
            }

            if (startTransition && timer <= transitionTime)
            {
                float fogDensity = fogMat.GetFloat("_DensityMultiplier");
                float fogRange = fogMat.GetFloat("_End");
                fogMat.SetFloat("_DensityMultiplier", Mathf.Lerp(fogDensity, 0, timer / transitionTime));
                fogMat.SetFloat("_End", Mathf.Lerp(fogRange, 100000, timer / transitionTime));
                timer += Time.deltaTime;
            }
            else
            {
                startTransition = false;
            }
        }

        
        
        // Track visibility for analytics (good visibility when percent > 0.5)
        bool isVisible = percent > 0.5f;
        DeathAnalytics.Instance?.SetVisibility(isVisible);
    }

    public void StartDepletion()
    {
        depleteSpeed = depleteRate;
    }
}
