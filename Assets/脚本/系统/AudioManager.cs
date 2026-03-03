using UnityEngine;

/// <summary>
/// 简单 AudioManager：挂在场景的持久化对象上（GameManager 同级）。
/// 把 musicSource 指向一个循环的 Music AudioSource，把 sfxSourcePrefab 指向一个预制的 AudioSource 用于实例化 3D 音效。
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager I;
    public AudioSource musicSource;
    public AudioSource sfxSourcePrefab;

    void Awake()
    {
        if (I == null) { I = this; DontDestroyOnLoad(gameObject); }
        else Destroy(gameObject);
    }

    public void PlayMusic(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;
        if (musicSource.clip == clip && musicSource.isPlaying) return;
        musicSource.clip = clip;
        musicSource.volume = volume;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void PlaySFXAt(AudioClip clip, Vector3 pos, float volume = 1f)
    {
        if (clip == null || sfxSourcePrefab == null) return;
        var src = Instantiate(sfxSourcePrefab, pos, Quaternion.identity);
        src.clip = clip;
        src.spatialBlend = 1f;
        src.volume = volume;
        src.Play();
        Destroy(src.gameObject, clip.length + 0.5f);
    }

    public void PlayOneShot(AudioClip clip, float volume = 1f)
    {
        if (clip == null || musicSource == null) return;
        musicSource.PlayOneShot(clip, volume);
    }
}