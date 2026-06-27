using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }

    private AudioSource musicSource;

    private void Awake()
    {
        Instance = this;

        musicSource = GetComponent<AudioSource>();
    }

    public void ChangeMusic(AudioClip music)
    {
        musicSource.Stop();

        if (music != null)
        {
            musicSource.clip = music;
            musicSource.Play();
        }
    }

    public void AdjustVolume(float volume)
    {
        musicSource.volume = volume;
    }
}
