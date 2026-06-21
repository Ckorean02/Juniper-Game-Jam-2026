using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance { get; private set; }
    private PlayerInput playerInput;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        playerInput = GetComponent<PlayerInput>();

    }

    public void EnableGameplay()
    {
        playerInput.SwitchCurrentActionMap("Gameplay");
    }

    public void EnableUI()
    {
        playerInput.SwitchCurrentActionMap("UI");
    }
}
