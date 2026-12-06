using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);
    }

    public List<AudioClip> clips = new List<AudioClip>();

    private AudioSource source;

    void Start()
    {
        source = GetComponent<AudioSource>();
    }

    public void PlayJumpSFX()
    {
        source.PlayOneShot(clips[0]);
    }
    public void PlayDieSFX()
    {
        source.PlayOneShot(clips[1]);
    }
    public void PlayHurtSFX()
    {
        source.PlayOneShot(clips[2]);
    }
    public void PlayLandSFX()
    {
        source.PlayOneShot(clips[3]);
    }
    public void PlayWinSFX()
    {
        source.PlayOneShot(clips[4]);
    }
    public void PlayCheckpointSFX()
    {
        source.PlayOneShot(clips[5]);
    }
    public void PlaySwordSFX()
    {
        source.PlayOneShot(clips[6]);
    }
}
