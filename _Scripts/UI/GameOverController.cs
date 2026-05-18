using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverController : MonoBehaviour
{
    public string firstLevelScene = "Level_01_Street";
    public string mainMenuScene = "MainMenu";

    public void OnRetryClicked()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayUIClick();
        SceneManager.LoadScene(firstLevelScene);
    }

    public void OnMainMenuClicked()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayUIClick();
        SceneManager.LoadScene(mainMenuScene);
    }
}