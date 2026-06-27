using System;
using System.Collections;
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
    private bool isMoving;
    private bool wasMoving;
    private bool isFrozen;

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
        if (isFrozen) return;
        HandleMovement();
    }

    private void HandleMovement()
    {
        moveDir = move.action.ReadValue<float>();
        Vector3 newPos = transform.position + moveDir * Vector3.right * moveSpeed * Time.deltaTime;
        transform.position = ClampToCameraView(newPos);

        isMoving = moveDir != 0f;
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
        transform.position = new Vector3(position.x, transform.position.y, 0);
    }

    public void SetFrozen(bool frozen)
    {
        isFrozen = frozen;

        if (frozen && wasMoving)
        {
            // Stop reporting movement immediately rather than leaving
            // OnMovement stuck on "moving" while frozen.
            OnMovement?.Invoke(false, 0f);
            wasMoving = false;
        }
    }

    private Vector3 ClampToCameraView(Vector3 position)
    {
        if (Camera.main == null)
        {
            return position;
        }

        float camHeight = Camera.main.orthographicSize;
        float camWidth = camHeight * Camera.main.aspect;

        float minX = Camera.main.transform.position.x - camWidth;
        float maxX = Camera.main.transform.position.x + camWidth;

        position.x = Mathf.Clamp(position.x, minX, maxX);

        return position;
    }

    public bool IsMoving()
    {
        return isMoving;
    }
}