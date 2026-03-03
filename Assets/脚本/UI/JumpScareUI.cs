using UnityEngine;
using UnityEngine.UI;
using System.Collections;

/// <summary>
/// 控制屏幕跳 scare 覆盖层（全屏 Image），并播放短特效
/// </summary>
public class JumpScareUI : MonoBehaviour
{
    public static JumpScareUI I;
    public Image overlay;
    public float fadeInTime = 0.12f;
    public float holdTime = 0.3f;
    public float fadeOutTime = 0.4f;

    void Awake() { if (I == null) I = this; else Destroy(gameObject); }

    public void PlayJumpScare()
    {
        if (overlay == null) return;
        StartCoroutine(DoJumpScare());
    }

    IEnumerator DoJumpScare()
    {
        float t = 0f;
        Color c = overlay.color;
        while (t < fadeInTime)
        {
            t += Time.unscaledDeltaTime;
            c.a = Mathf.Lerp(0f, 1f, t / fadeInTime);
            overlay.color = c;
            yield return null;
        }
        yield return new WaitForSecondsRealtime(holdTime);
        t = 0f;
        while (t < fadeOutTime)
        {
            t += Time.unscaledDeltaTime;
            c.a = Mathf.Lerp(1f, 0f, t / fadeOutTime);
            overlay.color = c;
            yield return null;
        }
        c.a = 0f;
        overlay.color = c;
    }
}
