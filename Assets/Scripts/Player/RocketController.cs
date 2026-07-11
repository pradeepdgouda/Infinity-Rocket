using UnityEngine;
using UnityEngine.InputSystem;

public class RocketController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float forwardSpeed = 20f;
    [SerializeField] private float horizontalSpeed = 8f;
    [SerializeField] private float horizontalLimit = 6f;

    private PlayerControls controls;
    private Vector2 moveInput;

    [Header("Visual")]

    [SerializeField]
    private Transform visual;

    [SerializeField]
    private float maxTilt = 25f;

    [SerializeField]
    private float tiltSpeed = 6f;

    private float currentHorizontalVelocity;

    private void Awake()
    {
        controls = new PlayerControls();
    }

    private void OnEnable()
    {
        controls.Enable();

        controls.Player.Move.performed += OnMove;
        controls.Player.Move.canceled += OnMove;
    }

    private void OnDisable()
    {
        controls.Player.Move.performed -= OnMove;
        controls.Player.Move.canceled -= OnMove;

        controls.Disable();
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    private void Update()
    {
        MoveForward();
        MoveHorizontal();
        TiltRocket();
    }

    private void MoveForward()
    {
        transform.Translate(Vector3.forward * forwardSpeed * Time.deltaTime);
    }

    private void MoveHorizontal()
    {
        Vector3 position = transform.position;

        float targetVelocity = moveInput.x * horizontalSpeed;

        currentHorizontalVelocity = Mathf.Lerp(
            currentHorizontalVelocity,
            targetVelocity,
            8f * Time.deltaTime);

        position.x += currentHorizontalVelocity * Time.deltaTime;

        position.x = Mathf.Clamp(
            position.x,
            -horizontalLimit,
            horizontalLimit);

        transform.position = position;
    }

    private void TiltRocket()
    {
        if (visual == null)
            return;

        float targetTilt = -moveInput.x * maxTilt;

        Quaternion targetRotation =
            Quaternion.Euler(0f, 0f, targetTilt);

        visual.localRotation =
            Quaternion.Slerp(
                visual.localRotation,
                targetRotation,
                tiltSpeed * Time.deltaTime);
    }
}