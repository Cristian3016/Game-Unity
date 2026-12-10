using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioSource sfxSource;

    [SerializeField] private AudioClip jump;
    [SerializeField] private AudioClip fruitCollect;
    [SerializeField] private AudioClip damage;
    [SerializeField] private AudioClip checkpoint;
    [SerializeField] private AudioClip levelComplete;
    [SerializeField] private AudioClip gameOver;
    [SerializeField] private AudioClip buttonClick;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (sfxSource == null)
        {
            sfxSource = GetComponent<AudioSource>();
        }
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    public void PlayJump()
    {
        PlaySound(jump);
    }

    public void PlayFruitCollect()
    {
        PlaySound(fruitCollect);
    }

    public void PlayDamage()
    {
        PlaySound(damage);
    }

    public void PlayCheckpoint()
    {
        PlaySound(checkpoint);
    }

    public void PlayLevelComplete()
    {
        PlaySound(levelComplete);
    }

    public void PlayGameOver()
    {
        PlaySound(gameOver);
    }

    public void PlayButtonClick()
    {
        PlaySound(buttonClick);
    }

    public void StopAllSounds()
    {
        if (sfxSource != null)
        {
            sfxSource.Stop();
        }
    }
}