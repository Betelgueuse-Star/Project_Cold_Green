
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }

    [Header("Music")]
    [SerializeField] private SoundSO mainMusic;
    [SerializeField] private SoundSO secondaryMusic;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;

    private bool isPlayingSecondary;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogError("There is more than one MusicManager");
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        PlayMainMusic();
    }

    private void Update()
    {
        // Return to the main music when the secondary music ends.
        if (isPlayingSecondary && !audioSource.isPlaying)
        {
            PlayMainMusic();
        }
    }

    public void PlayMainMusic()
    {
        isPlayingSecondary = false;

        if (mainMusic == null)
            return;

        audioSource.Stop();
        audioSource.clip = mainMusic.GetClip();
        audioSource.volume = mainMusic.volume;
        audioSource.pitch = 1f;
        audioSource.outputAudioMixerGroup = mainMusic.mixerGroup;
        audioSource.loop = true;
        audioSource.Play();
    }

    public void PlaySecondaryMusic()
    {
        if (secondaryMusic == null)
            return;

        isPlayingSecondary = true;

        audioSource.Stop();
        audioSource.clip = secondaryMusic.GetClip();
        audioSource.volume = secondaryMusic.volume;
        audioSource.pitch = 1f;
        audioSource.outputAudioMixerGroup = secondaryMusic.mixerGroup;
        audioSource.loop = false;
        audioSource.Play();
    }

    public void ToggleSecondaryMusic()
    {
        if (isPlayingSecondary)
        {
            PlayMainMusic();
        }
        else
        {
            PlaySecondaryMusic();
        }
    }
}
