using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Scene Names")]
    public string firstLevelScene = "Level_01_Street";
    public string settingsScene = "Settings";

    public void OnStartClicked()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayUIClick();
        SceneManager.LoadScene(firstLevelScene);
    }

    public void OnSettingsClicked()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayUIClick();
        SceneManager.LoadScene(settingsScene);
    }

    public void OnQuitClicked()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayUIClick();
        Debug.Log("Quit pressed");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}