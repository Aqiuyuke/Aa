using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System.Collections;

/// <summary>
/// 控制 URP Volume 中后期参数（Vignette / Chromatic Aberration / Color Adjustments）
/// </summary>
public class PostProcessingController : MonoBehaviour
{
    public Volume volume;
    Vignette vignette;
    ChromaticAberration chroma;
    ColorAdjustments colorAdjust;

    void Start()
    {
        if (volume == null) Debug.LogWarning("PostProcessingController: 请把 Volume 指定到组件。");
        if (volume && volume.profile != null)
        {
            volume.profile.TryGet(out vignette);
            volume.profile.TryGet(out chroma);
            volume.profile.TryGet(out colorAdjust);
        }
    }

    public void PlayScareEffect(float duration = 1f)
    {
        StartCoroutine(DoScare(duration));
    }

    IEnumerator DoScare(float duration)
    {
        float t = 0f;
        float startV = vignette ? vignette.intensity.value : 0f;
        float startC = chroma ? chroma.intensity.value : 0f;
        float startS = colorAdjust ? colorAdjust.saturation.value : 0f;

        float targetV = 0.6f;
        float targetC = 1f;
        float targetS = -50f;

        while (t < duration * 0.3f)
        {
            t += Time.unscaledDeltaTime;
            float p = t / (duration * 0.3f);
            if (vignette) vignette.intensity.value = Mathf.Lerp(startV, targetV, p);
            if (chroma) chroma.intensity.value = Mathf.Lerp(startC, targetC, p);
            if (colorAdjust) colorAdjust.saturation.value = Mathf.Lerp(startS, targetS, p);
            yield return null;
        }

        yield return new WaitForSecondsRealtime(duration * 0.4f);

        t = 0f;
        while (t < duration * 0.3f)
        {
            t += Time.unscaledDeltaTime;
            float p = t / (duration * 0.3f);
            if (vignette) vignette.intensity.value = Mathf.Lerp(targetV, startV, p);
            if (chroma) chroma.intensity.value = Mathf.Lerp(targetC, startC, p);
            if (colorAdjust) colorAdjust.saturation.value = Mathf.Lerp(targetS, startS, p);
            yield return null;
        }
    }
}