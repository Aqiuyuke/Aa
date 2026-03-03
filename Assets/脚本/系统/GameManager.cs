using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

/// <summary>
/// 全局管理单例：负责暂停、场景重载等。
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager I;
    public CanvasGroup fadeCanvas;

    void Awake()
    {
        if (I == null) { I = this; DontDestroyOnLoad(gameObject); }
        else { Destroy(gameObject); return; }
    }

    void Start()
    {
        Screen.orientation = ScreenOrientation.LandscapeLeft;
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
    }

    public void Pause(bool p)
    {
        Time.timeScale = p ? 0f : 1f;
    }

    public void GameOver()
    {
        StartCoroutine(ReloadCoroutine());
    }

    IEnumerator ReloadCoroutine()
    {
        if (fadeCanvas)
        {
            for (float t = 0; t <= 1f; t += Time.unscaledDeltaTime) { fadeCanvas.alpha = t; yield return null; }
        }
        yield return new WaitForSecondsRealtime(1f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        Time.timeScale = 1f;
    }
}