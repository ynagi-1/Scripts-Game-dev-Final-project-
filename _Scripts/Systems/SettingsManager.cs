using UnityEngine;
using System;

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager Instance;

    public static float MasterVolume { get; private set; } = 1f;
    public static float BGMVolume    { get; private set; } = 0.7f;
    public static float SFXVolume    { get; private set; } = 1f;

    public static bool ShadowsOn { get; private set; } = true;

    public static KeyCode AttackKey { get; private set; } = KeyCode.Space;
    public static KeyCode DashKey   { get; private set; } = KeyCode.E;
    public static KeyCode RunKey    { get; private set; } = KeyCode.LeftShift;

    public static string PreviousScene = "MainMenu";
    public static bool LoadedAdditively = false;

    public static event Action OnVolumeChanged;
    public static event Action OnShadowsChanged;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        Load();
        ApplyShadows();
    }

    public void SetMasterVolume(float v) { MasterVolume = Mathf.Clamp01(v); Save(); OnVolumeChanged?.Invoke(); }
    public void SetBGMVolume(float v)    { BGMVolume    = Mathf.Clamp01(v); Save(); OnVolumeChanged?.Invoke(); }
    public void SetSFXVolume(float v)    { SFXVolume    = Mathf.Clamp01(v); Save(); OnVolumeChanged?.Invoke(); }

    public void SetShadows(bool on)
    {
        ShadowsOn = on; Save(); ApplyShadows();
        OnShadowsChanged?.Invoke();
    }

    public void SetAttackKey(KeyCode k) { AttackKey = k; Save(); }
    public void SetDashKey(KeyCode k)   { DashKey   = k; Save(); }
    public void SetRunKey(KeyCode k)    { RunKey    = k; Save(); }

    void Save()
    {
        PlayerPrefs.SetFloat("MasterVolume", MasterVolume);
        PlayerPrefs.SetFloat("BGMVolume",    BGMVolume);
        PlayerPrefs.SetFloat("SFXVolume",    SFXVolume);
        PlayerPrefs.SetInt("ShadowsOn",  ShadowsOn ? 1 : 0);
        PlayerPrefs.SetInt("AttackKey",  (int)AttackKey);
        PlayerPrefs.SetInt("DashKey",    (int)DashKey);
        PlayerPrefs.SetInt("RunKey",     (int)RunKey);
        PlayerPrefs.Save();
    }

    void Load()
    {
        MasterVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        BGMVolume    = PlayerPrefs.GetFloat("BGMVolume",    0.7f);
        SFXVolume    = PlayerPrefs.GetFloat("SFXVolume",    1f);
        ShadowsOn    = PlayerPrefs.GetInt("ShadowsOn", 1) == 1;
        AttackKey    = (KeyCode)PlayerPrefs.GetInt("AttackKey", (int)KeyCode.Space);
        DashKey      = (KeyCode)PlayerPrefs.GetInt("DashKey",   (int)KeyCode.E);
        RunKey       = (KeyCode)PlayerPrefs.GetInt("RunKey",    (int)KeyCode.LeftShift);
    }

    void ApplyShadows()
    {
        QualitySettings.shadows = ShadowsOn ? ShadowQuality.All : ShadowQuality.Disable;
    }
}