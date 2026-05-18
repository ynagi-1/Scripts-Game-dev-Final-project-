using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 5f;
    public float runSpeed = 8f;

    [Header("Attack")]
    public float attackDuration = 0.5f;
    public int attackDamage = 25;
    public float attackRange = 1.2f;
    public float damageDelay = 0.2f;

    [Header("Dodge")]
    public float dodgeSpeed = 16f;
    public float dodgeDuration = 0.25f;
    public float dodgeCooldown = 1f;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Vector2 moveInput;
    private bool isDead = false;

    private bool isAttacking = false;
    private float attackTimer = 0f;

    private bool isDodging = false;
    private float dodgeTimer = 0f;
    private float dodgeCooldownTimer = 0f;
    private Vector2 dodgeDirection;

    private string currentClip = "";

    private enum FacingDirection { Down, Up, Side }
    private FacingDirection facing = FacingDirection.Down;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (isDead) return;

        // 临时测试
        if (Input.GetKeyDown(KeyCode.T))
        {
            var hp = GetComponent<PlayerHealth>();
            if (hp != null) hp.TakeDamage(10);
        }
        if (Input.GetKeyDown(KeyCode.K))
        {
            var hp = GetComponent<PlayerHealth>();
            if (hp != null) hp.TakeDamage(9999);
        }

        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");
        moveInput = new Vector2(x, y).normalized;
        bool isMoving = moveInput.magnitude > 0.1f;

        if (isMoving)
        {
            if (Mathf.Abs(x) > Mathf.Abs(y))
            {
                facing = FacingDirection.Side;
                spriteRenderer.flipX = x > 0;
            }
            else if (y < 0)
            {
                facing = FacingDirection.Down;
                spriteRenderer.flipX = false;
            }
            else
            {
                facing = FacingDirection.Up;
                spriteRenderer.flipX = false;
            }
        }

        if (dodgeCooldownTimer > 0f) dodgeCooldownTimer -= Time.deltaTime;

        if (isDodging)
        {
            dodgeTimer -= Time.deltaTime;
            if (dodgeTimer <= 0f)
            {
                isDodging = false;
                currentClip = "";
            }
            else return;
        }

        if (isAttacking)
        {
            attackTimer -= Time.deltaTime;
            if (attackTimer <= 0f)
            {
                isAttacking = false;
                currentClip = "";
            }
            else return;
        }

        if (Input.GetKeyDown(SettingsManager.DashKey) && dodgeCooldownTimer <= 0f && isMoving)
        {
            isDodging = true;
            dodgeTimer = dodgeDuration;
            dodgeCooldownTimer = dodgeCooldown;
            dodgeDirection = moveInput;

            switch (facing)
            {
                case FacingDirection.Down: PlayClip("Player_Jump_Down"); break;
                case FacingDirection.Up:   PlayClip("Player_Jump_Up");   break;
                case FacingDirection.Side: PlayClip("Player_Jump_Side"); break;
            }
            return;
        }

        if (Input.GetKeyDown(SettingsManager.AttackKey))
        {
            isAttacking = true;
            attackTimer = attackDuration;

            switch (facing)
            {
                case FacingDirection.Down: PlayClip("Player_Punch");      break;
                case FacingDirection.Up:   PlayClip("Player_Punch_Up");   break;
                case FacingDirection.Side: PlayClip("Player_Punch_Side"); break;
            }

            if (AudioManager.Instance != null) AudioManager.Instance.PlayPlayerPunch();

            StartCoroutine(DamageAfterDelay(damageDelay));
            return;
        }

        string clip = isMoving ? "Player_Run_" : "Player_Idle_";
        switch (facing)
        {
            case FacingDirection.Down: clip += "Down"; break;
            case FacingDirection.Up:   clip += "Up";   break;
            case FacingDirection.Side: clip += "Side"; break;
        }
        PlayClip(clip);
    }

    IEnumerator DamageAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (isDead) yield break;

        Vector2 attackPos = transform.position;
        switch (facing)
        {
            case FacingDirection.Down: attackPos += Vector2.down * 0.5f; break;
            case FacingDirection.Up:   attackPos += Vector2.up * 0.5f; break;
            case FacingDirection.Side: attackPos += (spriteRenderer.flipX ? Vector2.right : Vector2.left) * 0.5f; break;
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPos, attackRange);
        foreach (var hit in hits)
        {
            var enemy = hit.GetComponent<EnemyHealth>();
            if (enemy != null && !enemy.IsDead())
                enemy.TakeDamage(attackDamage);
        }
    }

    void FixedUpdate()
    {
        if (isDead) return;

        if (isDodging)
        {
            rb.linearVelocity = dodgeDirection * dodgeSpeed;
            return;
        }

        float speed = Input.GetKey(SettingsManager.RunKey) ? runSpeed : walkSpeed;
        rb.linearVelocity = moveInput * speed;
    }

    void PlayClip(string clipName)
    {
        if (clipName == currentClip) return;
        currentClip = clipName;
        animator.Play(clipName);
    }

    public void Die()
    {
        isDead = true;
        rb.linearVelocity = Vector2.zero;
        PlayClip("Player_Death");
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Vector2 attackPos = transform.position;
        var sr = GetComponent<SpriteRenderer>();
        switch (facing)
        {
            case FacingDirection.Down: attackPos += Vector2.down * 0.5f; break;
            case FacingDirection.Up:   attackPos += Vector2.up * 0.5f; break;
            case FacingDirection.Side: attackPos += (sr != null && sr.flipX ? Vector2.right : Vector2.left) * 0.5f; break;
        }
        Gizmos.DrawWireSphere(attackPos, attackRange);
    }
}