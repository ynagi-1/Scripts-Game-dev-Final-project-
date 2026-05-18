using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    public AudioSource bgmSource;
    public AudioSource sfxSource;

    [Header("BGM")]
    public AudioClip menuBGM;
    public AudioClip level1BGM;
    public AudioClip level2BGM;

    [Header("UI SFX")]
    public AudioClip uiClickSFX;

    [Header("Player SFX")]
    public AudioClip playerPunchSFX;
    public AudioClip playerDeathSFX;

    [Header("Enemy SFX")]
    public AudioClip zombieIdleSFX;
    public AudioClip zombieHurtSFX;
    public AudioClip zombieAttackSFX;
    public AudioClip fleshImpactSFX;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (bgmSource == null) bgmSource = gameObject.AddComponent<AudioSource>();
        if (sfxSource == null) sfxSource = gameObject.AddComponent<AudioSource>();
        bgmSource.loop = true;
    }

    void OnEnable()
    {
        SettingsManager.OnVolumeChanged += RefreshVolumes;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SettingsManager.OnVolumeChanged -= RefreshVolumes;
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void Start()
    {
        RefreshVolumes();
        PlayBGMForScene(SceneManager.GetActiveScene().name);
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode == LoadSceneMode.Additive) return;
        PlayBGMForScene(scene.name);
    }

    void RefreshVolumes()
    {
        if (bgmSource != null) bgmSource.volume = SettingsManager.MasterVolume * SettingsManager.BGMVolume;
        if (sfxSource != null) sfxSource.volume = SettingsManager.MasterVolume * SettingsManager.SFXVolume;
    }

    public void PlayBGMForScene(string sceneName)
    {
        switch (sceneName)
        {
            case "MainMenu":
            case "Settings":
            case "GameOver":
            case "WinScreen":
                PlayBGM(menuBGM);
                break;
            case "Level_01_Street":
                PlayBGM(level1BGM);
                break;
            case "Level_02_Night":
                PlayBGM(level2BGM);
                break;
        }
    }

    public void PlayBGM(AudioClip clip)
    {
        if (clip == null) { bgmSource.Stop(); return; }
        if (bgmSource.clip == clip && bgmSource.isPlaying) return;
        bgmSource.clip = clip;
        bgmSource.Play();
    }

    public void PlaySFX(AudioClip clip, float volumeScale = 1f)
    {
        if (clip == null) return;
        sfxSource.PlayOneShot(clip, SettingsManager.MasterVolume * SettingsManager.SFXVolume * volumeScale);
    }

    public void PlayUIClick()      => PlaySFX(uiClickSFX);
    public void PlayPlayerPunch()  => PlaySFX(playerPunchSFX);
    public void PlayPlayerDeath()  => PlaySFX(playerDeathSFX);
    public void PlayZombieIdle()   => PlaySFX(zombieIdleSFX, 0.6f);
    public void PlayZombieHurt()   => PlaySFX(zombieHurtSFX);
    public void PlayZombieAttack() => PlaySFX(zombieAttackSFX);
    public void PlayFleshImpact()  => PlaySFX(fleshImpactSFX);
}
