using UnityEngine;

/// <summary>
/// 控制恐惧值（或心跳强度），由游戏事件修改数值（例如接近鬼、被看见、受到惊吓）
/// -- 负责控制心跳音量、画面震动强度等
/// </summary>
public class FearSystem : MonoBehaviour
{
    public static FearSystem I;
    public float fear = 0f; // 0 - 1
    public float fearDecayRate = 0.05f;
    public AudioClip heartbeatClip;
    AudioSource heartbeatSource;

    void Awake()
    {
        if (I == null) { I = this; DontDestroyOnLoad(gameObject); }
        else Destroy(gameObject);
    }

    void Start()
    {
        if (heartbeatClip != null)
        {
            heartbeatSource = gameObject.AddComponent<AudioSource>();
            heartbeatSource.clip = heartbeatClip;
            heartbeatSource.loop = true;
            heartbeatSource.spatialBlend = 0f;
            heartbeatSource.volume = 0f;
            heartbeatSource.Play();
        }
    }

    void Update()
    {
        fear = Mathf.Clamp01(fear - fearDecayRate * Time.unscaledDeltaTime);
        if (heartbeatSource) heartbeatSource.volume = Mathf.Lerp(0f, 1f, fear);
    }

    public void AddFear(float amount)
    {
        fear = Mathf.Clamp01(fear + amount);
    }
}
