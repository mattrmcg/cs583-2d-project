using UnityEngine;

public class DamageDealer : MonoBehaviour
{
    public int damage = 20;

    private void OnTriggerEnter2D(Collider2D other) {
        // check if the other has a health script
        Health enemyHealth = other.GetComponent<Health>();

        if (enemyHealth != null && other.CompareTag("Enemy")) {
            enemyHealth.TakeDamage(damage);
        }
    }
}
