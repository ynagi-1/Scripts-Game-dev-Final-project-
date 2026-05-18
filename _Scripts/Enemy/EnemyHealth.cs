using UnityEngine;
using UnityEngine.Events;
using System.Collections;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health")]
    public int maxHealth = 50;
    public int currentHealth;

    [Header("Score")]
    public int scoreOnKill = 100;

    [Header("Hit Feedback")]
    public float knockbackForce = 8f;
    public float knockbackDuration = 0.15f;
    public float flashDuration = 0.08f;

    [Header("VFX")]
    public GameObject bloodPrefab;

    public UnityEvent OnDeath;

    private EnemyAI ai;
    private SpriteRenderer spriteRenderer;
    private Transform playerTf;
    private bool isDead = false;
    private Coroutine flashRoutine;

    void Awake()
    {
        currentHealth = maxHealth;
        ai = GetComponent<EnemyAI>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) playerTf = p.transform;
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;
        currentHealth -= damage;

        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(FlashWhite());

        if (bloodPrefab != null)
            Instantiate(bloodPrefab, transform.position, Quaternion.identity);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayFleshImpact();
            AudioManager.Instance.PlayZombieHurt();
        }

        if (playerTf != null && ai != null)
        {
            Vector2 dir = ((Vector2)(transform.position - playerTf.position)).normalized;
            ai.ApplyKnockback(dir, knockbackForce, knockbackDuration);
        }

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
    }

    IEnumerator FlashWhite()
    {
        spriteRenderer.color = new Color(3f, 3f, 3f, 1f);
        yield return new WaitForSeconds(flashDuration);
        spriteRenderer.color = Color.white;
    }

    void Die()
    {
        isDead = true;
        OnDeath?.Invoke();

        if (bloodPrefab != null)
        {
            var burst = Instantiate(bloodPrefab, transform.position, Quaternion.identity);
            var ps = burst.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                var emission = ps.emission;
                emission.SetBurst(0, new ParticleSystem.Burst(0f, 40));
            }
        }

        if (ScoreManager.Instance != null)
            ScoreManager.Instance.AddScore(scoreOnKill);
        if (ai != null) ai.Die();
        Destroy(gameObject, 1.5f);
    }

    public bool IsDead() => isDead;
}