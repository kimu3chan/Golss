using UnityEngine;
using UnityEngine.InputSystem;

public class FirstPersonController_Dreamscape : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 3f;
    public float sprintSpeed = 6f;
    public float crouchSpeed = 1.5f;
    public float jumpForce = 5f;
    public float gravity = 20f;

    [Header("Mouse Look")]
    public Camera playerCamera;
    public float lookSpeedX = 2f;
    public float lookSpeedY = 2f;
    public float upperLookLimit = 80f;
    public float lowerLookLimit = -80f;

    [Header("Sprint / Crouch")]
    public bool canSprint = true;
    public bool isCrouching;
    public bool duringCrouchAnim;

    private CharacterController characterController;
    private Vector3 moveDirection;
    private Vector2 currentInput;
    private float rotationX = 0f;

    private bool isSprinting =>
        canSprint && Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed;

    private bool ShouldJump =>
        Keyboard.current != null &&
        Keyboard.current.spaceKey.wasPressedThisFrame &&
        characterController.isGrounded;

    void Start()
    {
        characterController = GetComponent<CharacterController>();

        // ✅ 카메라 자동 할당 (에러 해결 핵심)
        if (playerCamera == null)
        {
            playerCamera = GetComponentInChildren<Camera>();
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        HandleMovementInput();
        HandleMouseLook();
        HandleJump();
        ApplyFinalMovement();
    }

    private void HandleMovementInput()
    {
        float vertical = 0f;
        float horizontal = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed) vertical += 1f;
            if (Keyboard.current.sKey.isPressed) vertical -= 1f;
            if (Keyboard.current.dKey.isPressed) horizontal += 1f;
            if (Keyboard.current.aKey.isPressed) horizontal -= 1f;
        }

        float speed =
            isCrouching ? crouchSpeed :
            isSprinting ? sprintSpeed :
            walkSpeed;

        currentInput = new Vector2(vertical * speed, horizontal * speed);

        float moveDirectionY = moveDirection.y;
        moveDirection =
            (transform.forward * currentInput.x) +
            (transform.right * currentInput.y);
        moveDirection.y = moveDirectionY;
    }

    private void HandleMouseLook()
    {
        if (Mouse.current == null || playerCamera == null) return;

        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        rotationX -= mouseDelta.y * lookSpeedY;
        rotationX = Mathf.Clamp(rotationX, lowerLookLimit, upperLookLimit);

        playerCamera.transform.localRotation =
            Quaternion.Euler(rotationX, 0, 0);

        transform.rotation *=
            Quaternion.Euler(0, mouseDelta.x * lookSpeedX * 0.01f, 0);
    }

    private void HandleJump()
    {
        if (ShouldJump)
        {
            moveDirection.y = jumpForce;
        }
    }

    private void ApplyFinalMovement()
    {
        if (!characterController.isGrounded)
        {
            moveDirection.y -= gravity * Time.deltaTime;
        }

        characterController.Move(moveDirection * Time.deltaTime);
    }
}
