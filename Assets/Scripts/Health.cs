using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Collections;

public class Health : MonoBehaviour
{
    public int maxHealth = 100;
    private int currentHealth;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip deathSound;

    [Header("UI Reference")]
    public Slider healthSlider;

    public float criticalHitWindow = 2f;
    private float nextCritWindowEndTime;

    private Animator anim;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
        anim = GetComponent<Animator>();

        if (healthSlider != null) {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
    }

    // Update is called once per frame
    public void TakeDamage(int damage) {

        if (gameObject.tag == "Player") { // if player is taking damage
            anim.SetTrigger("Hurt");
        } else { // if enemy is taking damage
            if (Time.time <= nextCritWindowEndTime) {
                anim.SetTrigger("Hurt");
                currentHealth -= damage * 4; // critical hit
            }
        }

        currentHealth -= damage;
        Debug.Log(gameObject.name + " took damage! Health: " + currentHealth);

        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }

        if (currentHealth <= 0) {
            Die();
        }
    }

    public void SetNewCritWindow() {
        nextCritWindowEndTime = Time.time + criticalHitWindow;
    }

    void Die() {
        if (audioSource != null && deathSound != null) {
            audioSource.PlayOneShot(deathSound);
        }

        anim.SetTrigger("Death");
        Debug.Log(gameObject.name + " Died!");

        GetComponent<Collider2D>().enabled = false;

        if (GetComponent<PlayerCombat>() != null) {
            GetComponent<PlayerCombat>().enabled = false;
            GetComponent<PlayerMovement>().enabled = false;
            PlayerInput playerInput = GetComponent<PlayerInput>();
            playerInput.actions.FindActionMap("Player").Disable();
        }

        if (GetComponent<EnemyCombat>() != null) {
            GetComponent<EnemyCombat>().StopAllCoroutines();
            GetComponent<EnemyCombat>().enabled = false;
        }

        StartCoroutine(DelayedObjectDestruction());
    }

    // wait 3 seconds before destroying the gameObject and triggering the end game screen
    private IEnumerator DelayedObjectDestruction() {
        yield return new WaitForSeconds(2.5f);

        Destroy(gameObject);

        GameManager gm = Object.FindFirstObjectByType<GameManager>();
        gm.EndGame(false);

    }
    
}
