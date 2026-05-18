using UnityEngine;
using TMPro;
using System.Collections;

public class ScoreUI : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;

    [Header("Count Animation")]
    public float countDelay = 0.02f; 

    private int displayedScore = 0;
    private Coroutine countRoutine;

    void Start()
    {
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.OnScoreChanged.AddListener(OnScoreChanged);
            displayedScore = ScoreManager.Instance.currentScore;
            UpdateText(displayedScore);
            UpdateHighScore();
        }
    }

    void OnScoreChanged(int newScore)
    {
        if (countRoutine != null) StopCoroutine(countRoutine);
        countRoutine = StartCoroutine(CountUp(newScore));
    }

    IEnumerator CountUp(int target)
    {
        while (displayedScore < target)
        {
            displayedScore++;
            UpdateText(displayedScore);
            yield return new WaitForSeconds(countDelay);
        }
        UpdateHighScore();
    }

    void UpdateText(int value)
    {
        if (scoreText != null) scoreText.text = "Lives Taken: " + value;
    }

    void UpdateHighScore()
    {
        if (highScoreText != null && ScoreManager.Instance != null)
            highScoreText.text = "Highest: " + ScoreManager.Instance.GetHighScore();
    }
}
