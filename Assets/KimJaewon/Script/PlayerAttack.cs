using UnityEngine;
using UnityEngine.InputSystem;
using StarterAssets;

public class PlayerAttack : MonoBehaviour
{
    [Header("무기 및 이펙트")]
    [SerializeField] private Weapon playerWeapon;
    [SerializeField] private GameObject combo_effect_1;
    [SerializeField] private GameObject combo_effect_2;
    [SerializeField] private GameObject combo_effect_3;

    [Header("공격 설정")]
    public int maxComboCount = 3;
    public float attackErgCost = 40f;
    public float attackCooldown = 0.05f;

    [Header("사운드 설정")]
    public AudioSource audioSource;   // 오디오 소스
    public AudioClip[] attackSounds; // 콤보별 사운드 (배열 크기 3으로 설정)

    [Header("상태")]
    public bool IsAttacking; 
    public int comboIndex = 0;

    private Animator _anim;
    private float _lastAttackTime;
    private int _effectToPlay;
    private ThirdPersonController _controller;
    private Skill_Controller _skillController; 

    void Awake()
    {
        _anim = GetComponent<Animator>();
        _controller = GetComponent<ThirdPersonController>();
        _skillController = GetComponentInChildren<Skill_Controller>(); 
        
        // AudioSource 자동 할당
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
        
        DisableAllEffects();
        if (playerWeapon == null) playerWeapon = GetComponentInChildren<Weapon>();
    }

    void Update()
    {
        // 공격 중이거나 스킬 사용 중이면 입력 무시
        if (IsAttacking) return;
        if (_skillController != null && _skillController.isSkillUsing) return;

        if (_controller != null)
        {
            if (!_controller.Grounded || _controller.IsRolling) return;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (Time.time >= _lastAttackTime + attackCooldown)
            {
                if (PlayerManager.instance != null && PlayerManager.instance.Erg >= attackErgCost)
                {
                    StartAttack();
                }
            }
        }
    }

    void StartAttack()
    {
        IsAttacking = true; 
        _lastAttackTime = Time.time;
        PlayerManager.instance.Erg -= attackErgCost;

        _effectToPlay = comboIndex;
        _anim.SetInteger("AttackIndex", comboIndex);
        _anim.SetTrigger("Attack");

        comboIndex = (comboIndex + 1) % maxComboCount;
    }

    // 애니메이션 이벤트에서 호출되는 시점
    public void OnAttackStart()
    {
        DisableAllEffects();
        
        // 1. 이펙트 활성화
        if (_effectToPlay == 0 && combo_effect_1) combo_effect_1.SetActive(true);
        else if (_effectToPlay == 1 && combo_effect_2) combo_effect_2.SetActive(true);
        else if (_effectToPlay == 2 && combo_effect_3) combo_effect_3.SetActive(true);

        // 2. 사운드 재생 (핵심 추가 부분)
        PlayAttackSound(_effectToPlay);

        if (playerWeapon != null) playerWeapon.EnableWeapon();
    }

    private void PlayAttackSound(int index)
    {
        if (audioSource != null && attackSounds != null && index < attackSounds.Length)
        {
            if (attackSounds[index] != null)
            {
                // 공격감이 살도록 피치를 살짝 랜덤하게 변조
                audioSource.pitch = Random.Range(0.95f, 1.05f);
                audioSource.PlayOneShot(attackSounds[index]);
            }
        }
    }

    public void EndAttack()
    {
        DisableAllEffects();
        if (playerWeapon != null) playerWeapon.DisableWeapon();
        IsAttacking = false; 
    }

    private void DisableAllEffects()
    {
        if (combo_effect_1) combo_effect_1.SetActive(false);
        if (combo_effect_2) combo_effect_2.SetActive(false);
        if (combo_effect_3) combo_effect_3.SetActive(false);
    }
}