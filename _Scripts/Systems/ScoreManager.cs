using UnityEngine;
using UnityEngine.Events;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    public int currentScore = 0;
    public UnityEvent<int> OnScoreChanged;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
    }

    public void AddScore(int amount)
    {
        currentScore += amount;
        OnScoreChanged?.Invoke(currentScore);

        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        if (currentScore > highScore)
            PlayerPrefs.SetInt("HighScore", currentScore);
    }

    public int GetHighScore() => PlayerPrefs.GetInt("HighScore", 0);
}