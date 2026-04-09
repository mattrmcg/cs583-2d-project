using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System;
using System.Collections;

public class PlayerCombat : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip dodgeSound;
    public AudioClip attackSound;
    public AudioClip hitSound;

    [Header("Attack Settings")]
    public float attackRange = 1.2f; // circular hitbox buffer
    public float offsetDistance = 0.5f; // offset in front of player
    public int damageValue = 20;
    public float attackCooldown = 0.5f; // cooldown between attacks
    public LayerMask enemyLayer; // enemy layer

    [Header("Dodge Settings")]
    public float dashSpeed = 12f; // dodge speed
    public float dashDuration = 0.25f; // duration of movement
    public float iFrameDuration = 0.3f; // invulnerability duration
    public float dodgeCooldown = 1.0f; // player can't spam dodges

    [Header("Stamina Settings")]
    public float maxStamina = 100f;
    public float stamina;
    public float dodgeStaminaCost = 30f;
    public float staminaRegenRate = 20f;
    public float staminaRegenDelay = 2f;
    public Slider staminaSlider;

    private float nextAttackTime = 0f; // next time player can attack again
    private float nextDodgeTime = 0f; // next time player can dodge again
    private float lastDodgeTime = -Mathf.Infinity;

    [HideInInspector] public bool isInvulnerable = false;
    private bool isDashing = false;

    private Animator anim;
    private Rigidbody2D rb;
    private Vector2 lastMoveDirection = new Vector2(0, -1); // default facing down

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

        if (staminaSlider != null) {
            staminaSlider.maxValue = maxStamina;
            stamina = maxStamina;
            staminaSlider.value = stamina;
        }
        
    }

    public void UpdateDirection(Vector2 dir) {
        if (dir.magnitude > 0.1f) {
            lastMoveDirection = dir.normalized;
        }
    }

    public void OnAttack(InputValue value) {
        if (value.isPressed && !isDashing && Time.time >= nextAttackTime) {
            PerformAttack();
        }
    }

    public void OnDodge(InputValue value) {
        if (value.isPressed && !isDashing && Time.time >= nextDodgeTime && stamina >= dodgeStaminaCost) {
            stamina -= dodgeStaminaCost;
            lastDodgeTime = Time.time;
            staminaSlider.value = stamina;

            StartCoroutine(DodgeRoutine());
        }
    }

    IEnumerator DodgeRoutine() {
        isDashing = true;
        isInvulnerable = true;

        if (audioSource != null && dodgeSound != null) {
            audioSource.PlayOneShot(dodgeSound);
        }

        nextDodgeTime = Time.time + dodgeCooldown; // set next dodge time

        anim.SetTrigger("Dodge");

        // Optional: Visual cue for I-Frames (semi-transparent)
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        sr.color = new Color(1, 1, 1, 0.5f);

        float startTime = Time.time;

        while (Time.time < startTime + dashDuration) {
            rb.linearVelocity = lastMoveDirection * dashSpeed;
            yield return null;
        }

        rb.linearVelocity = Vector2.zero; // stop dash

        // wait for remaining invulnerability duration if it lasts longer than the dash
        float remainingIFrame = iFrameDuration - dashDuration;
        if (remainingIFrame > 0) {
            yield return new WaitForSeconds(remainingIFrame);
        }

        sr.color = Color.white;
        isInvulnerable = false;
        isDashing = false;
    }

    void PerformAttack() {
        if (audioSource != null && attackSound != null) {
            audioSource.PlayOneShot(attackSound);
        }

        nextAttackTime = Time.time + attackCooldown;

        anim.SetTrigger("Attack");

        // calculate the center of buffer circle
        Vector2 spawnPos = (Vector2)transform.position + (lastMoveDirection * offsetDistance);

        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(spawnPos, attackRange, enemyLayer);
        
        bool playerHitEnemy = false;
        foreach (Collider2D enemy in hitEnemies) {
            Health enemyHealth = enemy.GetComponent<Health>();
            if (enemyHealth != null) {
                enemyHealth.TakeDamage(damageValue);
                playerHitEnemy = true;
            }
        }

        if (audioSource != null) {
            if (playerHitEnemy && hitSound != null) {
                audioSource.PlayOneShot(hitSound);
            } else if (!playerHitEnemy && attackSound != null) {
                audioSource.PlayOneShot(attackSound);
            }
        }
    }

    // see hitbox while editing
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Vector2 previewPos = (Vector2)transform.position + (lastMoveDirection * offsetDistance);
        Gizmos.DrawWireSphere(previewPos, attackRange);
    }

    // Update is called once per frame
    void Update() {
        if (Time.time > lastDodgeTime + staminaRegenDelay && stamina < maxStamina) {
            stamina += staminaRegenRate * Time.deltaTime;
            stamina = Mathf.Min(stamina, maxStamina);
            staminaSlider.value = stamina;
        }
    }
}
