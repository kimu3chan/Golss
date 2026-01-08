using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private InputSystem_Actions controls;
    private Rigidbody rb;
    private Vector2 moveInput;

    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float jumpForce = 5f; // 점프 힘

    [Header("Ground Check")]
    public bool isGrounded; // 바닥 체크 (무한 점프 방지)

    void Awake()
    {
        controls = new InputSystem_Actions();
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        // [핵심] 점프 액션 연결: 버튼을 '누른 순간(started)' Jump 함수 실행
        controls.Player.Jump.started += ctx => Jump();
    }

    void OnEnable() => controls.Player.Enable();
    void OnDisable() => controls.Player.Disable();

    void Update()
    {
        moveInput = controls.Player.Move.ReadValue<Vector2>();
        
        // 캐릭터가 바닥에 있는지 간단하게 체크 (레이캐스트 등을 쓰면 더 정확함)
        // 여기서는 y 속도가 거의 0이면 바닥이라고 가정
        isGrounded = Mathf.Abs(rb.linearVelocity.y) < 0.01f;
    }

    void FixedUpdate()
    {
        Move();
    }

    void Move()
    {
        Vector3 targetVelocity = new Vector3(moveInput.x * moveSpeed, rb.linearVelocity.y, moveInput.y * moveSpeed);
        rb.linearVelocity = targetVelocity;
    }

    void Jump()
    {
        // 바닥일 때만 점프 가능하게 함
        if (isGrounded)
        {
            // 위쪽 방향으로 순간적인 힘을 가함
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }
}