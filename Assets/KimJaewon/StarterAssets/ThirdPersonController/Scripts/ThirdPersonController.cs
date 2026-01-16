using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace StarterAssets
{
    [RequireComponent(typeof(CharacterController))]
    public class ThirdPersonController : MonoBehaviour
    {
        [Header("플레이어 이동")]
        public float MoveSpeed = 2.0f;
        public float SprintSpeed = 5.335f;
        public float RotationSmoothTime = 0.12f;
        public float SpeedChangeRate = 10.0f;

        [Header("락온 설정")]
        public bool isLockOn = false;
        private Transform _lockOnTarget;
        [Tooltip("락온 시 타겟을 바라보는 높이 오프셋")]
        public float lockOnHeightOffset = 1.5f;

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

        [Header("카메라")]
        public GameObject CinemachineCameraTarget;
        public float TopClamp = 70.0f;
        public float BottomClamp = -30.0f;

        [Header("감도 설정")]
        public float MouseSensitivity = 1.0f;
        public float ControllerSensitivity = 2.0f;

        [Header("구르기")]
        public float RollSpeed = 10f;
        public float RollDuration = 0.5f;

        [Header("행동 제약")]
        public bool canMove = true;
        public bool canAct = true;

        public bool IsRolling => _isRolling;

        private Animator _animator;
        private CharacterController _controller;
        private StarterAssetsInputs _input;
        private PlayerInput _playerInput;
        private GameObject _mainCamera;
        private PlayerAttack _playerAttack;
        private Skill_Controller _skillController; 

        private float _cinemachineTargetYaw;
        private float _cinemachineTargetPitch;
        private float _speed;
        private float _animationBlend;
        private float _targetRotation;
        private float _rotationVelocity;
        private float _verticalVelocity;
        private float _jumpTimeoutDelta;
        private float _fallTimeoutDelta;
        private float _rollTimer;

        private bool _isRolling;
        private Vector3 _rollDirection;

        private void Awake()
        {
            _mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
            _playerAttack = GetComponent<PlayerAttack>();
            // 자식 오브젝트에서 Skill_Controller를 찾음
            _skillController = GetComponentInChildren<Skill_Controller>(); 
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
            HandleLockOnInput();

            // 자식의 스킬 상태를 매 프레임 체크
            if (_skillController == null) _skillController = GetComponentInChildren<Skill_Controller>();
            bool isSkillUsing = _skillController != null && _skillController.isSkillUsing;
            bool isAttacking = _playerAttack != null && _playerAttack.IsAttacking;

            // 스킬 사용 중이거나 공격 중이면 모든 이동 차단 및 조기 종료
            if (isSkillUsing || isAttacking || !canMove)
            {
                StopAllMovementValues();
                return;
            }

            if (_isRolling)
            {
                canAct = false;
                RollMove();
                _input.jump = false;
                _input.roll = false;
                return;
            }

            canAct = Grounded;
            JumpAndGravity();
            HandleRoll();
            Move();
        }

        private void StopAllMovementValues()
        {
            _input.move = Vector2.zero;
            _input.jump = false;
            _input.roll = false;
            _input.sprint = false;
            _speed = 0f;
            _animationBlend = 0f;
            
            if (_animator != null)
            {
                _animator.SetFloat("Speed", 0f);
                _animator.SetFloat("MotionSpeed", 0f);
            }

            ApplyGravity();
            _controller.Move(new Vector3(0, _verticalVelocity * Time.deltaTime, 0));
        }

        private void Move()
        {
            if (!canMove) return;
            bool isSprinting = _input.sprint && PlayerManager.instance != null && PlayerManager.instance.Erg > 0 && _input.move != Vector2.zero;
            float targetSpeed = _input.move == Vector2.zero ? 0.0f : (isSprinting ? SprintSpeed : MoveSpeed);
            if (isSprinting && Grounded) PlayerManager.instance.Erg -= 15f * Time.deltaTime;

            float currentHorizontalSpeed = new Vector3(_controller.velocity.x, 0f, _controller.velocity.z).magnitude;
            _speed = Mathf.Lerp(currentHorizontalSpeed, targetSpeed, Time.deltaTime * SpeedChangeRate);
            _animationBlend = Mathf.Lerp(_animationBlend, targetSpeed, Time.deltaTime * SpeedChangeRate);

            Vector3 inputDirection = new Vector3(_input.move.x, 0f, _input.move.y).normalized;
            if (_input.move != Vector2.zero)
            {
                _targetRotation = Mathf.Atan2(inputDirection.x, inputDirection.z) * Mathf.Rad2Deg + _mainCamera.transform.eulerAngles.y;
                float rotation = Mathf.SmoothDampAngle(transform.eulerAngles.y, _targetRotation, ref _rotationVelocity, RotationSmoothTime);
                transform.rotation = Quaternion.Euler(0f, rotation, 0f);
            }

            Vector3 targetDirection = Quaternion.Euler(0f, _targetRotation, 0f) * Vector3.forward;
            _controller.Move(targetDirection.normalized * (_speed * Time.deltaTime) + Vector3.up * _verticalVelocity * Time.deltaTime);
            _animator.SetFloat("Speed", _animationBlend);
            _animator.SetFloat("MotionSpeed", _input.move.sqrMagnitude > 0 ? 1f : 0f);
        }

        private void GroundedCheck()
        {
            Vector3 spherePosition = new Vector3(transform.position.x, transform.position.y - GroundedOffset, transform.position.z);
            Grounded = Physics.CheckSphere(spherePosition, GroundedRadius, GroundLayers, QueryTriggerInteraction.Ignore);
            _animator.SetBool("Grounded", Grounded);
        }

        private void JumpAndGravity()
        {
            if (Grounded)
            {
                _fallTimeoutDelta = FallTimeout;
                _animator.SetBool("Jump", false);
                _animator.SetBool("FreeFall", false);
                if (_verticalVelocity < 0f) _verticalVelocity = -2f;
                if (_input.jump && _jumpTimeoutDelta <= 0f && canAct)
                {
                    if (PlayerManager.instance != null && PlayerManager.instance.Erg >= 30f)
                    {
                        PlayerManager.instance.Erg -= 30f;
                        _verticalVelocity = Mathf.Sqrt(JumpHeight * -2f * Gravity);
                        _animator.SetBool("Jump", true);
                    }
                    _input.jump = false;
                }
                if (_jumpTimeoutDelta >= 0f) _jumpTimeoutDelta -= Time.deltaTime;
            }
            else
            {
                _jumpTimeoutDelta = JumpTimeout;
                if (_fallTimeoutDelta >= 0f) _fallTimeoutDelta -= Time.deltaTime;
                else _animator.SetBool("FreeFall", true);
                _input.jump = false;
            }
            _verticalVelocity += Gravity * Time.deltaTime;
        }

        private void HandleRoll()
        {
            if (_input.roll && Grounded && !_isRolling && canAct)
            {
                if (PlayerManager.instance != null && PlayerManager.instance.Erg >= 10f)
                {
                    PlayerManager.instance.Erg -= 10f;
                    _isRolling = true;
                    _rollTimer = RollDuration;
                    _rollDirection = _input.move != Vector2.zero ? Quaternion.Euler(0f, _targetRotation, 0f) * Vector3.forward : transform.forward;
                    _animator.SetTrigger("Roll");
                }
                _input.roll = false;
            }
            if (!Grounded) _input.roll = false;
        }

        private void RollMove()
        {
            _rollTimer -= Time.deltaTime;
            _controller.Move(_rollDirection * RollSpeed * Time.deltaTime);
            _verticalVelocity += Gravity * Time.deltaTime;
            _controller.Move(Vector3.up * _verticalVelocity * Time.deltaTime);
            if (_rollTimer <= 0f) _isRolling = false;
        }

        private void ApplyGravity()
        {
            _verticalVelocity += Gravity * Time.deltaTime;
        }

        private void HandleLockOnInput()
        {
            if (Mouse.current.middleButton.wasPressedThisFrame)
            {
                if (!isLockOn)
                {
                    GameObject boss = GameObject.FindGameObjectWithTag("Boss");
                    if (boss != null)
                    {
                        _lockOnTarget = boss.transform;
                        isLockOn = true;
                    }
                }
                else
                {
                    isLockOn = false;
                    _lockOnTarget = null;
                }
            }
        }

        private void CameraRotation()
        {
            if (isLockOn && _lockOnTarget != null)
            {
                Vector3 lookDir = _lockOnTarget.position - CinemachineCameraTarget.transform.position;
                lookDir.y += lockOnHeightOffset; 
                Quaternion targetRot = Quaternion.LookRotation(lookDir);
                Vector3 euler = targetRot.eulerAngles;
                float targetPitch = euler.x;
                if (targetPitch > 180) targetPitch -= 360f;
                _cinemachineTargetYaw = euler.y;
                _cinemachineTargetPitch = Mathf.Clamp(targetPitch, BottomClamp, TopClamp);
            }
            else if (_input.look.sqrMagnitude >= 0.01f)
            {
                bool isMouse = _playerInput.currentControlScheme == "KeyboardMouse";
                float sensitivity = isMouse ? MouseSensitivity : ControllerSensitivity;
                float deltaTimeMultiplier = isMouse ? 1f : Time.deltaTime;
                _cinemachineTargetYaw += _input.look.x * deltaTimeMultiplier * sensitivity;
                _cinemachineTargetPitch += _input.look.y * deltaTimeMultiplier * sensitivity;
            }
            _cinemachineTargetYaw = ClampAngle(_cinemachineTargetYaw, float.MinValue, float.MaxValue);
            _cinemachineTargetPitch = ClampAngle(_cinemachineTargetPitch, BottomClamp, TopClamp);
            CinemachineCameraTarget.transform.rotation = Quaternion.Euler(_cinemachineTargetPitch, _cinemachineTargetYaw, 0f);
        }

        private void LateUpdate() => CameraRotation();

        private static float ClampAngle(float angle, float min, float max)
        {
            if (angle < -360f) angle += 360f;
            if (angle > 360f) angle -= 360f;
            return Mathf.Clamp(angle, min, max);
        }
    }
}