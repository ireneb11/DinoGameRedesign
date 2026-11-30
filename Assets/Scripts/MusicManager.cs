

using UnityEngine;
using UnityEngine.Audio;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    [Header("Músicas")]
    [SerializeField] public AudioClip menuMusic;
    [SerializeField] public AudioClip gameMusic;
    [SerializeField] public AudioClip minigameMusic;

    private AudioSource audioSource;
    [SerializeField] private AudioMixerGroup musicGroup;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.loop = true;
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;

        audioSource.outputAudioMixerGroup = musicGroup;
    }

    private void Start()
    {
        PlayMenuMusic();
    }

    public void PlayMenuMusic()
    {
        PlayMusic(menuMusic);
    }

    public void PlayGameMusic()
    {
        PlayMusic(gameMusic);
    }

    public void PlayMinigameMusic()
    {
        PlayMusic(minigameMusic);
    }

    private void PlayMusic(AudioClip music)
    {
        if (music == null)
        {
            Debug.LogWarning("No hay una canción asignada.");
            return;
        }

        if (audioSource.clip == music && audioSource.isPlaying)
            return;

        audioSource.clip = music;
        audioSource.Play();
    }

    public void StopMusic()
    {
        audioSource.Stop();
    }
}
