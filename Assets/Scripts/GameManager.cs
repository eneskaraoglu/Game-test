using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    private Text statusText;
    private Text hintText;
    private PlayerController2D player;
    private bool ended;

    public static GameManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (ended && UnityEngine.InputSystem.Keyboard.current != null && UnityEngine.InputSystem.Keyboard.current.rKey.wasPressedThisFrame)
        {
            Restart();
        }

        if (!ended && player != null && player.transform.position.y < -8f)
        {
            Lose("You fell! Press R to restart.");
        }
    }

    public void RegisterPlayer(PlayerController2D playerController)
    {
        player = playerController;
    }

    public void SetUi(Text status, Text hint)
    {
        statusText = status;
        hintText = hint;
    }

    public void Win()
    {
        if (ended)
        {
            return;
        }

        ended = true;
        statusText.text = "You Win! Press R to play again.";
        hintText.text = "Great job. Try improving your jump timing.";
    }

    public void Lose(string message)
    {
        if (ended)
        {
            return;
        }

        ended = true;
        statusText.text = message;
        hintText.text = "Move: A/D or Arrow Keys   Jump: Space";
    }

    private static void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
