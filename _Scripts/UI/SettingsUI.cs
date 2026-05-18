using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class SettingsUI : MonoBehaviour
{
    [Header("Volume Sliders")]
    public Slider masterSlider;
    public Slider bgmSlider;
    public Slider sfxSlider;

    [Header("Volume Value Labels (optional)")]
    public TMP_Text masterLabel;
    public TMP_Text bgmLabel;
    public TMP_Text sfxLabel;

    [Header("Shadows")]
    public Toggle shadowsToggle;

    [Header("Key Rebind")]
    public KeyRebindButton attackRebind;
    public KeyRebindButton dashRebind;
    public KeyRebindButton runRebind;

    [Header("Back")]
    public Button backButton;

    void Start()
    {
        masterSlider.value = SettingsManager.MasterVolume;
        bgmSlider.value    = SettingsManager.BGMVolume;
        sfxSlider.value    = SettingsManager.SFXVolume;

        masterSlider.onValueChanged.AddListener(v => { SettingsManager.Instance.SetMasterVolume(v); UpdateLabels(); });
        bgmSlider.onValueChanged.AddListener   (v => { SettingsManager.Instance.SetBGMVolume(v);    UpdateLabels(); });
        sfxSlider.onValueChanged.AddListener   (v => { SettingsManager.Instance.SetSFXVolume(v);    UpdateLabels(); });

        shadowsToggle.isOn = SettingsManager.ShadowsOn;
        shadowsToggle.onValueChanged.AddListener(v => SettingsManager.Instance.SetShadows(v));

        if (attackRebind) attackRebind.Initialize("Attack", SettingsManager.AttackKey, k => SettingsManager.Instance.SetAttackKey(k));
        if (dashRebind)   dashRebind  .Initialize("Dash",   SettingsManager.DashKey,   k => SettingsManager.Instance.SetDashKey(k));
        if (runRebind)    runRebind   .Initialize("Run",    SettingsManager.RunKey,    k => SettingsManager.Instance.SetRunKey(k));

        backButton.onClick.AddListener(OnBack);

        UpdateLabels();
    }

    void UpdateLabels()
    {
        if (masterLabel) masterLabel.text = Mathf.RoundToInt(SettingsManager.MasterVolume * 100) + "%";
        if (bgmLabel)    bgmLabel.text    = Mathf.RoundToInt(SettingsManager.BGMVolume    * 100) + "%";
        if (sfxLabel)    sfxLabel.text    = Mathf.RoundToInt(SettingsManager.SFXVolume    * 100) + "%";
    }

    public void OnBack()
   {
    if (AudioManager.Instance != null) AudioManager.Instance.PlayUIClick();
    if (SettingsManager.LoadedAdditively)
    {
        SettingsManager.LoadedAdditively = false;
        SceneManager.UnloadSceneAsync("Settings");
    }
    else
    {
        SceneManager.LoadScene(string.IsNullOrEmpty(SettingsManager.PreviousScene)
            ? "MainMenu" : SettingsManager.PreviousScene);
    }
   }
}
