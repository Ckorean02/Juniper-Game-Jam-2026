using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public static event Action OnInteractAction;
    
    [SerializeField] private float moveSpeed = 10.0f;
    private float moveDir;

    [SerializeField] private InputActionReference move;
    [SerializeField] private InputActionReference interact;

    private void Update()
    {
        HandleMovement();
    }

    private void HandleMovement()
    {
        // Move character
        moveDir = move.action.ReadValue<float>();
        transform.position += moveDir * Vector3.right * moveSpeed * Time.deltaTime;
    }

    private void OnEnable()
    {
        interact.action.performed += OnInteractInput;
    }

    private void OnDisable()
    {
        interact.action.performed -= OnInteractInput;
    }

    private void OnInteractInput(InputAction.CallbackContext obj)
    {
        OnInteractAction?.Invoke();
    }
}
