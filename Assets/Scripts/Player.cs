using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public static Player Instance { get; private set; }

    public static event Action OnInteractAction;
    public static event Action<bool, float> OnMovement;

    [SerializeField] private float moveSpeed = 10.0f;
    [SerializeField] private InputActionReference move;
    [SerializeField] private InputActionReference interact;

    private float moveDir;
    private bool wasMoving;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Update()
    {
        HandleMovement();
    }

    private void HandleMovement()
    {
        moveDir = move.action.ReadValue<float>();
        transform.position += moveDir * Vector3.right * moveSpeed * Time.deltaTime;

        bool isMoving = moveDir != 0f;
        if (isMoving != wasMoving)
        {
            OnMovement?.Invoke(isMoving, moveDir);
            wasMoving = isMoving;
        }
    }

    private void OnEnable()
    {
        move.action.Enable();
        interact.action.Enable();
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

    public void TeleportTo(Vector3 position)
    {
        // Only change X position
        transform.position  = new Vector3(position.x, transform.position.y, 0); 
    }
}