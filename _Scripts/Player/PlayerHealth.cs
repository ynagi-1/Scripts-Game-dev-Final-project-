using UnityEngine;
using UnityEngine.Events;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    public int maxHealth = 100;
    public int currentHealth;

    [Header("Invincibility")]
    public float invincibleDuration = 0.5f;
    private float invincibleTimer = 0f;

    [Header("Hit Feedback")]
    public float flashDuration = 0.08f;
    public int flashCount = 3;

    public UnityEvent<int, int> OnHealthChanged;
    public UnityEvent OnDeath;

    private PlayerController playerController;
    private SpriteRenderer spriteRenderer;
    private Coroutine flashRoutine;

    void Awake()
    {
        currentHealth = maxHealth;
        playerController = GetComponent<PlayerController>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (invincibleTimer > 0f) invincibleTimer -= Time.deltaTime;
    }

    public void TakeDamage(int damage)
    {
        if (invincibleTimer > 0f || currentHealth <= 0) return;

        currentHealth -= damage;
        invincibleTimer = invincibleDuration;

        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(FlashHit());

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
    }

    IEnumerator FlashHit()
    {
        for (int i = 0; i < flashCount; i++)
        {
            spriteRenderer.color = new Color(3f, 0.4f, 0.4f, 1f); // 过曝红
            yield return new WaitForSeconds(flashDuration);
            spriteRenderer.color = Color.white;
            yield return new WaitForSeconds(flashDuration);
        }
        spriteRenderer.color = Color.white;
    }

    public void Heal(int amount)
    {
        if (currentHealth <= 0) return;
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    void Die()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayPlayerDeath();
        OnDeath?.Invoke();
        if (playerController != null) playerController.Die();
    }
}