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
        _skillController = GetComponent<Skill_Controller>(); 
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

    public void OnAttackStart()
    {
        DisableAllEffects();
        if (_effectToPlay == 0 && combo_effect_1) combo_effect_1.SetActive(true);
        else if (_effectToPlay == 1 && combo_effect_2) combo_effect_2.SetActive(true);
        else if (_effectToPlay == 2 && combo_effect_3) combo_effect_3.SetActive(true);

        if (playerWeapon != null) playerWeapon.EnableWeapon();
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