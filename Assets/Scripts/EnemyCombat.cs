using UnityEngine;
using System.Collections;

public class EnemyCombat : MonoBehaviour
{
    [Header("Timing")]
    public float attackInterval = 3.0f; // time between attacks

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip attackSound;
    public AudioClip hitSound;

    [Header("Movement")]
    public float moveSpeed = 3.5f; // enemy move speed
    public float stopDistance = 1.2f; // distance to stop moving towards player

    [Header("Combat")]
    public int damage = 40;
    public float attackRange = 2.0f;
    public float attackCooldown = 2.0f; // time between enemy attacks
    public LayerMask playerLayer;

    private Animator anim;
    private Health enemyHealth;
    private Rigidbody2D rb;
    private Transform playerTransform;

    private bool isAttacking = false;
    private float nextAttackTime = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        anim = GetComponent<Animator>();
        enemyHealth = GetComponent<Health>();
        rb = GetComponent<Rigidbody2D>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) {
            playerTransform = playerObj.transform;
        }

        // start attack loop
        // StartCoroutine(AttackLoop());
    }

    Vector2 GetSpriteCenterPosition() {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null) {
            float halfHeight = sr.bounds.size.y / 2f;
            return (Vector2)transform.position + new Vector2(0, halfHeight);
        }

        return transform.position;
    }

    void Update() {
        if (playerTransform == null || isAttacking) {
            return;
        }

        Vector2 spriteCenter = GetSpriteCenterPosition();
        float distanceToPlayer = Vector2.Distance(spriteCenter, playerTransform.position);

        if (distanceToPlayer <= attackRange && Time.time >= nextAttackTime) {
            // in attack range and not waiting for cooldown = attack
            StartCoroutine(PerformAttack());
        } else if (distanceToPlayer > stopDistance) {
            // not in attack range = move towards player
            MoveTowardPlayer();
        } else {
            // in attack range but on attack cooldown = stop and wait 
            StopMoving();
        }
    }

    void MoveTowardPlayer() {
        Vector2 direction = (playerTransform.position - transform.position).normalized;
        rb.linearVelocity = direction * moveSpeed;

        anim.SetBool("IsMoving", true);

        if (direction.x < 0) {
            transform.localScale = new Vector3(1, 1, 1);
        } else if (direction.x > 0) {
            transform.localScale = new Vector3(-1, 1, 1);
        }

    }

    void StopMoving() {
        rb.linearVelocity = Vector2.zero;
        anim.SetBool("IsMoving", false);
    }

    IEnumerator PerformAttack() {
        isAttacking = true;
        StopMoving(); // Don't slide while swinging

        anim.SetTrigger("EnemyAttack");
        
        // Cooldown starts when the attack begins
        nextAttackTime = Time.time + attackCooldown;

        // Wait for the animation duration (adjust this to match your clip length)
        // This prevents the enemy from "chasing" mid-swing
        yield return new WaitForSeconds(1.0f); 

        isAttacking = false;
    }

    // called by animation event
    public void TriggerDamage() {
        Collider2D hitPlayer = Physics2D.OverlapCircle(transform.position, attackRange, playerLayer);

        if (hitPlayer != null) {
            PlayerCombat pCombat = hitPlayer.GetComponent<PlayerCombat>();

            if (pCombat != null && pCombat.isInvulnerable) {
                audioSource.PlayOneShot(attackSound);
                Debug.Log("DODGED!");
                enemyHealth.SetNewCritWindow();
                return; // exit function, no damage taken
            }

            Health hitPlayerHealth = hitPlayer.GetComponent<Health>();
            hitPlayerHealth.TakeDamage(damage);
            if (hitSound != null) {
                audioSource.PlayOneShot(hitSound);
            }
        } else {
            audioSource.PlayOneShot(attackSound);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Vector2 previewPos = (Vector2)transform.position + new Vector2(0, 1f);
        Gizmos.DrawWireSphere(previewPos, attackRange);
    }
}
