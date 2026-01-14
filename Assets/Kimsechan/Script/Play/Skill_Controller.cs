using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using StarterAssets;

public class Skill_Controller : MonoBehaviour
{
    [Header("Skill List")]
    public Skill_Base[] skills;

    [Header("UI (Auto Find)")]
    [HideInInspector] public Skill_Put put;
    [HideInInspector] public CoolTimeUI cooltimeUI;

    [Header("Animation Settings")]
    public Animator playerAnimator; 
    public string spellTriggerName = "OnSpell";

    private Select_Skill_Action input;

    // 변수 분리
    public bool isSkillUsing = false;    // true일 때 이동 불가 (0.8초)
    private bool isGlobalCooldown = false; // true일 때 다른 스킬 사용 불가 (스킬 쿨타임만큼)

    private ThirdPersonController _controller;
    private PlayerAttack _attack;

    void Awake()
    {
        input = new Select_Skill_Action();
        input.SelectSkill.AddCallbacks(new SelectSkillCallbacks(this));

        _controller = GetComponentInParent<ThirdPersonController>();
        _attack = GetComponentInParent<PlayerAttack>();

        if (playerAnimator == null) 
            playerAnimator = GetComponentInParent<Animator>();

        GameObject ui = GameObject.FindGameObjectWithTag("SelectUI");
        if (ui != null) put = ui.GetComponent<Skill_Put>();

        GameObject coolUI = GameObject.FindGameObjectWithTag("CoolUI");
        if (coolUI != null) cooltimeUI = coolUI.GetComponent<CoolTimeUI>();
    }

    void OnEnable() => input.SelectSkill.Enable();
    void OnDisable() => input.SelectSkill.Disable();

    private void UsingSkill()
    {
        // 글로벌 쿨타임 체크 (다른 스킬 사용 방지)
        if (put == null || cooltimeUI == null || isGlobalCooldown) return;
        
        if (_attack != null && _attack.IsAttacking) return;
        if (_controller != null && (_controller.IsRolling || !_controller.Grounded)) return;

        int index = put.skillnumber - 1;
        if (index < 0 || index >= skills.Length) return;

        Skill_Base skill = skills[index];
        if (skill == null || !skill.CanUse() || PlayerManager.instance.Mana < skill.manaCost) return;

        // 상태 잠금 시작
        isSkillUsing = true;     // 이동 정지 시작
        isGlobalCooldown = true; // 스킬 입력 차단 시작
        
        if (playerAnimator != null)
        {
            playerAnimator.SetTrigger(spellTriggerName);
        }

        PlayerManager.instance.Mana -= skill.manaCost;
        cooltimeUI.StartCoolTime(skill.cooldownTime);
        skill.UsingSkill(); 

        // [핵심] 이동 제한은 0.8초 후에 해제
        StartCoroutine(MoveLockRoutine(0.8f));
        
        // [핵심] 스킬 입력 제한은 스킬의 개별 쿨타임만큼 유지
        StartCoroutine(GlobalCooldownRoutine(skill.cooldownTime));
    }

    // 이동 제한 해제 코루틴
    private IEnumerator MoveLockRoutine(float lockTime)
    {
        yield return new WaitForSeconds(lockTime);
        isSkillUsing = false; // 0.8초 후 이동 가능해짐
    }

    // 다른 스킬 사용 제한 해제 코루틴
    private IEnumerator GlobalCooldownRoutine(float cooldownTime)
    {
        yield return new WaitForSeconds(cooldownTime);
        isGlobalCooldown = false; // 쿨타임 완료 후 다른 스킬 사용 가능
    }

    private class SelectSkillCallbacks : Select_Skill_Action.ISelectSkillActions
    {
        private readonly Skill_Controller controller;
        public SelectSkillCallbacks(Skill_Controller c) => controller = c;
        public void OnUsingSkill(InputAction.CallbackContext context)
        {
            if (context.performed) controller.UsingSkill();
        }
        public void OnSkillSelect(InputAction.CallbackContext context) { }
        public void OnSelect(InputAction.CallbackContext context) { }
    }
}