using UnityEngine;

public class SoundManager : MonoBehaviour
{
    [SerializeField] private AudioSource bgm;
    public AudioSource BGM
    {
        get { return bgm; }
    }
    [SerializeField] private AudioSource sfx;
    public AudioSource SFX
    {
        get { return sfx; }
    }

    [SerializeField] private AudioClip collect;
    [SerializeField] private AudioClip gameover;

    private bool initialized;

    public void Initialize()
    {
        if (initialized) return;
        initialized = true;
    }

    public void ChangeBGMVolume(float volume)
    {
        bgm.volume = volume;
    }

    public void ChangeSFXVolume(float volume)
    {
        sfx.volume = volume;
    }

    public void PlayCollect()
    {
        sfx.PlayOneShot(collect);
    }

    public void PlayGameOver()
    {
        sfx.PlayOneShot(gameover);
    }
}