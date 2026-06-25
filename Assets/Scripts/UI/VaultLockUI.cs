using UnityEngine;
using UnityEngine.InputSystem;

public class VaultLockUI : MonoBehaviour
{
    [SerializeField] private GameObject lockUIPanel;
    [SerializeField] private InputActionReference close; // the UI map's Cancel/Close action

    public bool IsOpen { get; private set; }

    private void OnEnable()
    {
        close.action.performed += OnCancel;
    }

    private void OnDisable()
    {
        close.action.performed -= OnCancel;
    }

    public void OpenLockUI()
    {
        IsOpen = true;
        lockUIPanel.SetActive(true);
        InputManager.Instance.EnableUI();
    }

    public void RequestClose()
    {
        IsOpen = false;
        lockUIPanel.SetActive(false);
        InputManager.Instance.EnableGameplay();
    }

    private void OnCancel(InputAction.CallbackContext context)
    {
        if (IsOpen) RequestClose();
    }
}