using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace StarterAssets
{
    [RequireComponent(typeof(CharacterController))]
#if ENABLE_INPUT_SYSTEM
    [RequireComponent(typeof(PlayerInput))]
#endif
    public class ThirdPersonController : MonoBehaviour
    {
        [Header("플레이어 이동")]
        public float MoveSpeed = 2.0f;
        public float SprintSpeed = 5.335f;
        public float RotationSmoothTime = 0.12f;
        public float SpeedChangeRate = 10.0f;

        [Header("점프 및 중력")]
        public float JumpHeight = 1.2f;
        public float Gravity = -15.0f;
        public float JumpTimeout = 0.50f;
        public float FallTimeout = 0.15f;

        [Header("상태 체크")]
        public bool Grounded = true;
        public float GroundedOffset = -0.14f;
        public float GroundedRadius = 0.28f;
        public LayerMask GroundLayers; 

        [Header("카메라 & 락온")]
        public GameObject CinemachineCameraTarget;
        public float TopClamp = 70.0f;
        public float BottomClamp = -30.0f;
        public Vector3 LockOnCameraOffset = new Vector3(0.5f, 0.4f, 0f); 
        public bool isLockOn = false;
        public Transform targetEnemy;
        public float lockOnDistance = 15f;
        public float lockOnSmoothTime = 15.0f;

        [Header("구르기")]
        public float RollSpeed = 10f;
        public float RollDuration = 0.5f;

        private Animator _animator;
        private CharacterController _controller;
        private StarterAssetsInputs _input;
        private PlayerInput _playerInput;
        private GameObject _mainCamera;
        private PlayerAttack _playerAttack;

        private float _cinemachineTargetYaw, _cinemachineTargetPitch, _speed, _animationBlend, _targetRotation, _rotationVelocity, _verticalVelocity;
        private float _jumpTimeoutDelta, _fallTimeoutDelta, _rollTimer;
        private bool _isRolling;
        private Vector3 _rollDirection, _defaultCameraPos;

        private void Awake()
        {
            if (_mainCamera == null) _mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
            if (CinemachineCameraTarget != null) _defaultCameraPos = CinemachineCameraTarget.transform.localPosition;
            _playerAttack = GetComponent<PlayerAttack>();
        }

        private void Start()
        {
            _animator = GetComponent<Animator>();
            _controller = GetComponent<CharacterController>();
            _input = GetComponent<StarterAssetsInputs>();
            _playerInput = GetComponent<PlayerInput>();
            _cinemachineTargetYaw = CinemachineCameraTarget.transform.rotation.eulerAngles.y;
            _jumpTimeoutDelta = JumpTimeout;
            _fallTimeoutDelta = FallTimeout;
        }

        private void Update()
        {
            GroundedCheck();
            if (PlayerManager.instance != null && PlayerManager.instance.isDead) { ApplyGravity(); return; }

            HandleLockOnInput();
            if (_isRolling) { RollMove(); return; }
            if (Grounded && _playerAttack != null && _playerAttack.IsAttacking) { StopMovement(); ApplyGravity(); return; }

            JumpAndGravity();
            HandleRoll();
            Move();
        }

        private void LateUpdate() { CameraRotation(); }

        private void GroundedCheck()
        {
            Vector3 spherePosition = new Vector3(transform.position.x, transform.position.y - GroundedOffset, transform.position.z);
            Grounded = Physics.CheckSphere(spherePosition, GroundedRadius, GroundLayers, QueryTriggerInteraction.Ignore);
            if (_animator != null) _animator.SetBool("Grounded", Grounded);
        }

        private void HandleLockOnInput()
        {
            if (Mouse.current != null && Mouse.current.middleButton.wasPressedThisFrame)
            {
                if (!isLockOn) TryLockOn();
                else { isLockOn = false; targetEnemy = null; }
            }

            if (isLockOn && (targetEnemy == null || Vector3.Distance(transform.position, targetEnemy.position) > lockOnDistance))
            {
                isLockOn = false;
                targetEnemy = null;
            }

            Vector3 targetOffset = isLockOn ? _defaultCameraPos + LockOnCameraOffset : _defaultCameraPos;
            CinemachineCameraTarget.transform.localPosition = Vector3.Lerp(CinemachineCameraTarget.transform.localPosition, targetOffset, Time.deltaTime * 5f);
        }

        private void TryLockOn()
        {
            Collider[] enemies = Physics.OverlapSphere(transform.position, lockOnDistance);
            float closestDist = Mathf.Infinity;
            Transform closestTarget = null;
            foreach (var col in enemies)
            {
                if (col.CompareTag("Enemy"))
                {
                    float dist = Vector3.Distance(transform.position, col.transform.position);
                    if (dist < closestDist) { closestDist = dist; closestTarget = col.transform; }
                }
            }
            if (closestTarget != null) { targetEnemy = closestTarget; isLockOn = true; }
        }

        private void CameraRotation()
        {
            if (isLockOn && targetEnemy != null)
            {
                Vector3 dir = (targetEnemy.position - transform.position).normalized;
                Quaternion lookRot = Quaternion.LookRotation(dir);
                _cinemachineTargetYaw = Mathf.LerpAngle(_cinemachineTargetYaw, lookRot.eulerAngles.y, Time.deltaTime * lockOnSmoothTime);
                Vector3 relativePos = targetEnemy.position - CinemachineCameraTarget.transform.position;
                float targetPitch = ClampAngle(-Mathf.Atan2(relativePos.y, new Vector2(relativePos.x, relativePos.z).magnitude) * Mathf.Rad2Deg, BottomClamp, TopClamp);
                _cinemachineTargetPitch = Mathf.LerpAngle(_cinemachineTargetPitch, targetPitch, Time.deltaTime * lockOnSmoothTime);
            }
            else if (_input.look.sqrMagnitude >= 0.01f)
            {
                float deltaTimeMultiplier = _playerInput.currentControlScheme == "KeyboardMouse" ? 1.0f : Time.deltaTime;
                _cinemachineTargetYaw += _input.look.x * deltaTimeMultiplier;
                _cinemachineTargetPitch += _input.look.y * deltaTimeMultiplier;
            }
            _cinemachineTargetYaw = ClampAngle(_cinemachineTargetYaw, float.MinValue, float.MaxValue);
            _cinemachineTargetPitch = ClampAngle(_cinemachineTargetPitch, BottomClamp, TopClamp);
            CinemachineCameraTarget.transform.rotation = Quaternion.Euler(_cinemachineTargetPitch, _cinemachineTargetYaw, 0.0f);
        }

        private void Move()
        {
            // 🔥 달리 기력 소모 로직 추가
            bool canSprint = PlayerManager.instance != null && PlayerManager.instance.Erg > 0;
            bool isSprinting = _input.sprint && canSprint && _input.move != Vector2.zero;

            float targetSpeed = _input.move == Vector2.zero ? 0.0f : (isSprinting ? SprintSpeed : MoveSpeed);
            
            if (isSprinting && Grounded) 
            {
                PlayerManager.instance.Erg -= 15f * Time.deltaTime; // 초당 15씩 소모
            }

            float currentHorizontalSpeed = new Vector3(_controller.velocity.x, 0.0f, _controller.velocity.z).magnitude;
            _speed = Mathf.Lerp(currentHorizontalSpeed, targetSpeed, Time.deltaTime * SpeedChangeRate);
            _animationBlend = Mathf.Lerp(_animationBlend, targetSpeed, Time.deltaTime * SpeedChangeRate);

            Vector3 targetDirection = Vector3.zero;
            if (isLockOn && targetEnemy != null)
            {
                _targetRotation = _cinemachineTargetYaw;
                float rotation = Mathf.SmoothDampAngle(transform.eulerAngles.y, _targetRotation, ref _rotationVelocity, RotationSmoothTime);
                transform.rotation = Quaternion.Euler(0, rotation, 0);
                Vector3 inputDirection = new Vector3(_input.move.x, 0.0f, _input.move.y).normalized;
                targetDirection = Quaternion.Euler(0, _mainCamera.transform.eulerAngles.y, 0) * inputDirection;
            }
            else if (_input.move != Vector2.zero)
            {
                _targetRotation = Mathf.Atan2(_input.move.x, _input.move.y) * Mathf.Rad2Deg + _mainCamera.transform.eulerAngles.y;
                float rotation = Mathf.SmoothDampAngle(transform.eulerAngles.y, _targetRotation, ref _rotationVelocity, RotationSmoothTime);
                transform.rotation = Quaternion.Euler(0, rotation, 0);
                targetDirection = Quaternion.Euler(0, _targetRotation, 0) * Vector3.forward;
            }

            _controller.Move(targetDirection.normalized * (_speed * Time.deltaTime) + Vector3.up * _verticalVelocity * Time.deltaTime);

            if (_animator != null)
            {
                _animator.SetFloat("Speed", _animationBlend);
                _animator.SetFloat("MotionSpeed", _input.move.sqrMagnitude > 0 ? 1f : 0f);
            }
        }

        private void JumpAndGravity()
        {
            if (Grounded)
            {
                _fallTimeoutDelta = FallTimeout;
                if (_animator != null) { _animator.SetBool("Jump", false); _animator.SetBool("FreeFall", false); }
                if (_verticalVelocity < 0.0f) _verticalVelocity = -2f;

                if (_input.jump && _jumpTimeoutDelta <= 0.0f)
                {
                    if (PlayerManager.instance != null && PlayerManager.instance.Erg >= 30f)
                    {
                        PlayerManager.instance.Erg -= 30f;
                        _verticalVelocity = Mathf.Sqrt(JumpHeight * -2f * Gravity);
                        if (_animator != null) _animator.SetBool("Jump", true);
                    }
                    _input.jump = false; 
                }
                if (_jumpTimeoutDelta >= 0.0f) _jumpTimeoutDelta -= Time.deltaTime;
            }
            else
            {
                _jumpTimeoutDelta = JumpTimeout;
                if (_fallTimeoutDelta >= 0.0f) _fallTimeoutDelta -= Time.deltaTime;
                else if (_animator != null) _animator.SetBool("FreeFall", true);
                _input.jump = false;
            }
            _verticalVelocity += Gravity * Time.deltaTime;
        }

        private void HandleRoll()
        {
            if (_input.roll && Grounded && !_isRolling)
            {
                if (PlayerManager.instance != null && PlayerManager.instance.Erg >= 10f)
                {
                    PlayerManager.instance.Erg -= 10f;
                    _isRolling = true;
                    _rollTimer = RollDuration;
                    if (_input.move != Vector2.zero)
                    {
                        float targetRot = Mathf.Atan2(_input.move.x, _input.move.y) * Mathf.Rad2Deg + _mainCamera.transform.eulerAngles.y;
                        _rollDirection = Quaternion.Euler(0, targetRot, 0) * Vector3.forward;
                        transform.rotation = Quaternion.Euler(0, targetRot, 0);
                    }
                    else { _rollDirection = transform.forward; }
                    _animator.SetTrigger("Roll");
                }
                _input.roll = false;
            }
        }

        private void RollMove()
        {
            _rollTimer -= Time.deltaTime;
            _controller.Move(_rollDirection * RollSpeed * Time.deltaTime);
            ApplyGravity();
            if (_rollTimer <= 0f) _isRolling = false;
        }

        private void ApplyGravity() { _verticalVelocity += Gravity * Time.deltaTime; _controller.Move(Vector3.up * _verticalVelocity * Time.deltaTime); }
        private void StopMovement() { _speed = 0f; _animationBlend = 0f; _animator.SetFloat("Speed", 0f); }
        private static float ClampAngle(float lfAngle, float lfMin, float lfMax) { if (lfAngle < -360f) lfAngle += 360f; if (lfAngle > 360f) lfAngle -= 360f; return Mathf.Clamp(lfAngle, lfMin, lfMax); }
        private void OnLand(AnimationEvent ev) { }
        private void OnFootstep(AnimationEvent ev) { }
        private void IncreaseComboIndex(AnimationEvent ev) { } 
        private void OnDrawGizmosSelected() { Gizmos.color = Grounded ? Color.green : Color.red; Gizmos.DrawSphere(new Vector3(transform.position.x, transform.position.y - GroundedOffset, transform.position.z), GroundedRadius); }
    }
}