using UnityEngine;
using System.Collections;

public class EnemyAI : MonoBehaviour
{
    [Header("Detection")]
    public float detectionRange = 6f;
    public float attackRange = 1.5f;

    [Header("Movement")]
    public float moveSpeed = 2f;

    [Header("Attack")]
    public int damage = 10;
    public float attackCooldown = 1.5f;
    public float attackDuration = 0.5f;
    public float damageDelay = 0.25f;

    private Transform player;
    private PlayerHealth playerHealth;
    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private bool isDead = false;
    private bool isAttacking = false;
    private float attackTimer = 0f;
    private float cooldownTimer = 0f;
    private string currentClip = "";
    private bool desiredFlipX = false;

    private float knockbackTimer = 0f;
    private Vector2 knockbackVelocity = Vector2.zero;

    private float idleSfxTimer;

    private enum FacingDirection { Down, Up, Side }
    private FacingDirection facing = FacingDirection.Down;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        idleSfxTimer = Random.Range(2f, 8f);
    }

    void Start()
    {
    var playerObj = GameObject.FindGameObjectWithTag("Player");
    if (playerObj != null)
    {
        player = playerObj.transform;
        playerHealth = playerObj.GetComponent<PlayerHealth>();
        var myCols = GetComponents<Collider2D>();
        var playerCols = playerObj.GetComponents<Collider2D>();
        foreach (var mc in myCols)
        {
            if (mc == null) continue;
            foreach (var pc in playerCols)
                if (pc != null) Physics2D.IgnoreCollision(mc, pc, true);
        }
    }
    }

    void Update()
    {
        if (isDead || player == null) return;

        if (knockbackTimer > 0f)
        {
            knockbackTimer -= Time.deltaTime;
            rb.linearVelocity = knockbackVelocity;
            return;
        }

        if (cooldownTimer > 0f) cooldownTimer -= Time.deltaTime;

        idleSfxTimer -= Time.deltaTime;
        if (idleSfxTimer <= 0f)
        {
            idleSfxTimer = Random.Range(6f, 14f);
            float playerDist = Vector2.Distance(transform.position, player.position);
            if (playerDist <= detectionRange + 4f && AudioManager.Instance != null)
                AudioManager.Instance.PlayZombieIdle();
        }

        if (isAttacking)
        {
            attackTimer -= Time.deltaTime;
            rb.linearVelocity = Vector2.zero;
            if (attackTimer <= 0f)
            {
                isAttacking = false;
                currentClip = "";
            }
            else return;
        }

        float dist = Vector2.Distance(transform.position, player.position);

        if (dist <= attackRange)
        {
            rb.linearVelocity = Vector2.zero;
            UpdateFacing();
            PlayClip("Zombie_Idle_" + FacingToSuffix());

            if (cooldownTimer <= 0f)
                StartAttack();
        }
        else if (dist <= detectionRange)
        {
            ChasePlayer();
        }
        else
        {
            Idle();
        }
    }

    void LateUpdate()
    {
        if (!isDead)
        {
            bool flip = desiredFlipX;
            if (facing == FacingDirection.Side && currentClip == "Zombie_Idle_Side")
            {
                flip = !flip;
            }
            spriteRenderer.flipX = flip;
        }
    }

    void ChasePlayer()
    {
        Vector2 dir = (player.position - transform.position).normalized;
        rb.linearVelocity = dir * moveSpeed;
        UpdateFacingFromVector(dir);
        PlayClip("Zombie_Walk_" + FacingToSuffix());
    }

    void Idle()
    {
        rb.linearVelocity = Vector2.zero;
        PlayClip("Zombie_Idle_" + FacingToSuffix());
    }

    void StartAttack()
    {
        isAttacking = true;
        attackTimer = attackDuration;
        cooldownTimer = attackCooldown;
        rb.linearVelocity = Vector2.zero;

        PlayClip("Zombie_Attack_" + FacingToSuffix());

        if (AudioManager.Instance != null) AudioManager.Instance.PlayZombieAttack();

        StartCoroutine(DamageAfterDelay(damageDelay));
    }

    IEnumerator DamageAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (isDead || player == null || playerHealth == null) yield break;

        float dist = Vector2.Distance(transform.position, player.position);
        if (dist <= attackRange + 0.3f)
            playerHealth.TakeDamage(damage);
    }

    void UpdateFacing()
    {
        Vector2 dir = (player.position - transform.position).normalized;
        UpdateFacingFromVector(dir);
    }

    void UpdateFacingFromVector(Vector2 dir)
    {
        if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
        {
            facing = FacingDirection.Side;
            desiredFlipX = dir.x > 0;
        }
        else if (dir.y < 0)
        {
            facing = FacingDirection.Down;
            desiredFlipX = false;
        }
        else
        {
            facing = FacingDirection.Up;
            desiredFlipX = false;
        }
    }

    string FacingToSuffix()
    {
        switch (facing)
        {
            case FacingDirection.Down: return "Down";
            case FacingDirection.Up:   return "Up";
            case FacingDirection.Side: return "Side";
        }
        return "Down";
    }

    void PlayClip(string clipName)
    {
        if (clipName == currentClip) return;
        currentClip = clipName;
        animator.Play(clipName);
    }

    public void ApplyKnockback(Vector2 dir, float force, float duration)
    {
        if (isDead) return;
        knockbackVelocity = dir.normalized * force;
        knockbackTimer = duration;
        isAttacking = false;
        attackTimer = 0f;
        currentClip = "";
    }

    public void Die()
    {
        isDead = true;
        rb.linearVelocity = Vector2.zero;
        knockbackTimer = 0f;
        PlayClip("Zombie_Death");
    }
}