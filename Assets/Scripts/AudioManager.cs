using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("背景音樂")]
    [SerializeField] private AudioSource backgroundMusicAudioSource;
    [SerializeField] private AudioClip backgroundMusicSource;

    [Header("音效")]
    [SerializeField] private AudioSource sfxAudioSource;
    [SerializeField] private AudioClip damge_sfx;
    [SerializeField] private AudioClip getItem_sfx;
    [SerializeField] private AudioClip attack_sfx;
    [SerializeField] private AudioClip enemyHurt_sfx;
    [SerializeField] private AudioClip explode_sfx;

    [Header("UI 音效")]
    [SerializeField] private AudioClip lose_sfx;
    [SerializeField] private AudioClip play_sfx;
    [SerializeField] private AudioClip button_sfx;

    private void Awake()
    {
        // 初始化單例模式
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        PlayBackgroundMusic();
    }

    #region BGM 背景音樂
    public void PlayBackgroundMusic()
    {
        if (backgroundMusicAudioSource != null && backgroundMusicSource != null)
        {
            backgroundMusicAudioSource.clip = backgroundMusicSource;
            backgroundMusicAudioSource.loop = true; // 通常背景音樂需要循環播放
            backgroundMusicAudioSource.Play();
        }
    }

    public void StopBackgroundMusic()
    {
        backgroundMusicAudioSource.Stop();
    }
    #endregion

    #region SFX 音效
    // 使用 PlayOneShot 可以讓多個音效同時重疊播放，不會互相覆蓋

    public void PlayDamageSFX()
    {
        sfxAudioSource.PlayOneShot(damge_sfx);
    }

    public void PlayGetItemSFX()
    {
        sfxAudioSource.PlayOneShot(getItem_sfx);
    }

    public void PlayAttackSFX()
    {
        sfxAudioSource.PlayOneShot(attack_sfx);
    }

    public void PlayEnemyHurtSFX()
    {
        sfxAudioSource.PlayOneShot(enemyHurt_sfx);
    }

    public void PlayExplodeSFX()
    {
        sfxAudioSource.PlayOneShot(explode_sfx);
    }

    public void PlayLoseSFX()
    {
        sfxAudioSource.PlayOneShot(lose_sfx);
    }

    public void PlayPlaySFX()
    {
        sfxAudioSource.PlayOneShot(play_sfx);
    }

    public void PlayButtonSFX()
    {
        sfxAudioSource.PlayOneShot(button_sfx);
    }
    #endregion

}
