using UnityEngine;
using UnityEngine.InputSystem;
using StarterAssets;

public class PlayerAttack : MonoBehaviour
{
    [Header("공격 설정")]
    public int MaxComboCount = 3;
    
    // 🔥 인스펙터에서 이 값을 수정하면 공격 시 소모되는 기력이 바뀝니다.
    [Range(0, 100)] // 슬라이더로 편하게 조절 가능하게 추가
    public float AttackErgCost = 40f; 
    
    public Weapon myWeapon;            

    [Header("상태 확인")]
    public bool isAttacking = false;
    public int comboIndex = 0;

    private Animator _anim;
    private ThirdPersonController _controller;

    public bool IsAttacking => isAttacking;

    void Awake()
    {
        _anim = GetComponent<Animator>();
        _controller = GetComponent<ThirdPersonController>();
        if (myWeapon != null) myWeapon.StopAttack();
    }

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame && !isAttacking)
        {
            if (_controller != null && _controller.Grounded)
            {
                // 🔥 인스펙터에서 설정한 AttackErgCost 만큼 있는지 체크
                if (PlayerManager.instance != null && PlayerManager.instance.Erg >= AttackErgCost)
                {
                    Attack();
                }
                else
                {
                    Debug.Log($"기력이 부족합니다! 필요량: {AttackErgCost}");
                }
            }
        }
    }

    public void Attack()
    {
        isAttacking = true;

        // 🔥 인스펙터에 입력한 값을 그대로 사용합니다.
        if (PlayerManager.instance != null)
        {
            PlayerManager.instance.Erg -= AttackErgCost; 
        }

        if (_anim != null)
        {
            _anim.SetInteger("AttackIndex", comboIndex);
            _anim.SetTrigger("Attack"); 
        }
    }

    public void OnAttackStart() => myWeapon?.StartAttack();
    public void OnAttackEnd() => myWeapon?.StopAttack();

    public void EndAttack()
    {
        isAttacking = false;
        comboIndex = (comboIndex + 1) % MaxComboCount;
        OnAttackEnd();
    }
}