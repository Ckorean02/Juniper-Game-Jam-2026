using System.Collections.Generic;
using UnityEngine;

public enum SFXType
{
    Clicking,
    DoorOpen,
    VaultOpen,
    VaultUnlock,
    Typing,
    MouseClick,
    TakeMoney,
    SadNoise,
    Snoring,
    Footsteps,
    VentOpen
}

[System.Serializable]
public class SFXEntry
{
    public SFXType type;
    public AudioClip[] clip;
    [Range(0f, 1f)] public float volume = 1f;
    public bool loop = false;
}

[CreateAssetMenu()]
public class AudioClipRefsSO : ScriptableObject
{
    public List<SFXEntry> sfxClips;
}
