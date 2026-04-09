using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public GameObject gameOverUI;
    public GameObject victoryUI;

    private bool gameHasEnded = false;

    public void EndGame(bool playerWon) {


        if (gameHasEnded) {
            return;
        }



        gameHasEnded = true;
        Debug.Log("Game over");

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        PlayerInput input = player.GetComponent<PlayerInput>();
        if (input != null) {
            Debug.Log("player input component not null");
        }
        input.actions.FindActionMap("UI").Enable();
        // input.SwitchCurrentActionMap("UI");

        if (playerWon) {
            victoryUI.SetActive(true);
        } else {
            gameOverUI.SetActive(true);
        }

    }

    public void Restart() {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
