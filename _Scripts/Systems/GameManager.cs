using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public static string LastCompletedLevel = "";
    private bool isGameOver = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
    }

    void Start()
    {
        var player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            var hp = player.GetComponent<PlayerHealth>();
            if (hp != null) hp.OnDeath.AddListener(LoseGame);
        }
    }

    public void WinGame()
    {
        if (isGameOver) return;
        isGameOver = true;
        Debug.Log("WIN!");
        LastCompletedLevel = SceneManager.GetActiveScene().name;

        var player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            var anim = player.GetComponent<Animator>();
            if (anim != null) anim.SetTrigger("Win");

            var ctrl = player.GetComponent<PlayerController>();
            if (ctrl != null) ctrl.enabled = false;
        }

        Invoke(nameof(LoadWinScene), 2f);
    }

    public void LoseGame()
    {
        if (isGameOver) return;
        isGameOver = true;
        Debug.Log("LOSE!");

        var player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            var anim = player.GetComponent<Animator>();
            if (anim != null) anim.SetTrigger("Lose");
        }

        Invoke(nameof(LoadLoseScene), 2f);
    }

    void LoadWinScene() => SceneManager.LoadScene("WinScreen");
    void LoadLoseScene() => SceneManager.LoadScene("GameOver");
}