using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class LevelMusicController : MonoBehaviour
{
    public static LevelMusicController Instance { get; private set; }

    [SerializeField, Range(0f, 1f)]
    private float pausedVolumeMultiplier = 0.4f;

    private AudioSource audioSource;
    private float normalVolume;

    private void Awake()
    {
        Instance = this;
        audioSource = GetComponent<AudioSource>();
        normalVolume = audioSource.volume;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void PauseMusic()
    {
        audioSource.volume = normalVolume * pausedVolumeMultiplier;
    }

    public void ResumeMusic()
    {
        audioSource.volume = normalVolume;
    }

    public void StopMusic()
    {
        audioSource.Stop();
    }
}