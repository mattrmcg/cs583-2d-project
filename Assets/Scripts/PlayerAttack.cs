using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerAttack : MonoBehaviour
{
    public GameObject hitbox;
    public Health playerHealth; // player health script
    public float attackDuration = 0.2f;
    public float parryWindow = 0.1f; // How long the parry lasts

    public void OnAttack(InputValue value) {
        if (value.isPressed) {
            StartCoroutine(PerformAttack());
        }
    }

    System.Collections.IEnumerator PerformAttack() {
        hitbox.SetActive(true); // swing sword
        yield return new WaitForSeconds(attackDuration);
        hitbox.SetActive(false); // retract sword
    }
}
