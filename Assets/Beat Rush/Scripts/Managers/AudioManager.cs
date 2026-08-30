using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip backgroundMusic;
    [SerializeField] private AudioClip hitSound;
    [SerializeField] private AudioClip missSound;

    public double MusicStartDspTime { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetActiveSong(AudioClip clip)
    {
        if (clip != null)
        {
            backgroundMusic = clip;
        }
    }

    public void PlayMusic()
    {
        if (musicSource == null || backgroundMusic == null)
        {
            Debug.LogWarning("AudioManager: Musikquelle oder Musikclip fehlt.");
            return;
        }

        musicSource.Stop();
        musicSource.clip = backgroundMusic;
        musicSource.loop = true;

        MusicStartDspTime = AudioSettings.dspTime + 0.1;
        musicSource.PlayScheduled(MusicStartDspTime);
    }

    public void StopMusic()
    {
        if (musicSource != null)
        {
            musicSource.Stop();
        }
    }

    public void PlayHit()
    {
        if (sfxSource != null && hitSound != null)
        {
            sfxSource.PlayOneShot(hitSound);
        }
    }

    public void PlayMiss()
    {
        if (sfxSource != null && missSound != null)
        {
            sfxSource.PlayOneShot(missSound);
        }
    }
}