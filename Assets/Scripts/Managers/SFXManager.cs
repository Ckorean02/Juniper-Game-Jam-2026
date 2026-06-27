using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance { get; private set; }
    [SerializeField] private AudioClipRefsSO audioClipRefsSO;

    [SerializeField] private AudioSource oneShotSource; // overlapping, non-looping SFX
    [SerializeField] private AudioSource loopSource;     // single looping SFX (e.g. footsteps)

    private Dictionary<SFXType, SFXEntry> sfxLookup;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        sfxLookup = audioClipRefsSO.sfxClips.ToDictionary(e => e.type, e => e);
    }

    // Main entry point — looks at the entry's own "loop" flag to decide how to play it
    public void PlaySound(SFXType type)
    {
        if (!sfxLookup.TryGetValue(type, out SFXEntry entry))
        {
            Debug.LogWarning($"No SFXEntry found for {type}");
            return;
        }

        AudioClip clip = entry.clip[Random.Range(0, entry.clip.Length)];

        if (entry.loop)
        {
            PlayLooped(clip, entry.volume);
        }
        else
        {
            PlayOneShot(clip, entry.volume);
        }
    }

    // Fire-and-forget, can overlap with itself and other one-shots
    private void PlayOneShot(AudioClip clip, float volume)
    {
        oneShotSource.PlayOneShot(clip, volume);
    }

    // Replaces whatever's currently looping
    private void PlayLooped(AudioClip clip, float volume)
    {
        loopSource.clip = clip;
        loopSource.volume = volume;
        loopSource.loop = true;
        loopSource.Play();
    }

    // Stop a specific looping SFX (e.g. footsteps stop when player stops moving)
    public void StopLoop(SFXType type)
    {
        if (sfxLookup.TryGetValue(type, out SFXEntry entry) && loopSource.clip == GetClipFromEntry(entry))
        {
            loopSource.Stop();
        }
    }

    // Stop whatever is currently looping, regardless of type
    public void StopLoop()
    {
        loopSource.Stop();
    }

    private AudioClip GetClipFromEntry(SFXEntry entry)
    {
        // used only for the StopLoop(type) safety check above
        return loopSource.clip != null && entry.clip.Contains(loopSource.clip) ? loopSource.clip : null;
    }
}