using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance { get; private set; }
    private AudioSource audioSource;
    
    void Awake()
    {
        instance = this;
    }
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource != null)
        {
            audioSource.playOnAwake = false; // 不自动播放默认音频，只由代码调用播放
            audioSource.enabled = true;      // 确保 AudioSource 是启用的，否则 PlayOneShot 没有声音
        }
    }
    public void PlaySound(AudioClip clip)
    {
        if (clip == null || audioSource == null || !audioSource.enabled) return;
        audioSource.PlayOneShot(clip);
    }
}
