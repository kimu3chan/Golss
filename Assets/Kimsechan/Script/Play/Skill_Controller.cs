using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Skill_Controller : MonoBehaviour
{
    [Header("Skill List")]
    public Skill_Base[] skills;

    [Header("UI (Auto Find)")]
    [HideInInspector] public Skill_Put put;
    [HideInInspector] public CoolTimeUI cooltimeUI;

    private Select_Skill_Action input;
    private bool onSkill = false;

    void Awake()
    {
        input = new Select_Skill_Action();
        input.SelectSkill.AddCallbacks(new SelectSkillCallbacks(this));

        GameObject ui = GameObject.FindGameObjectWithTag("SelectUI");
        if (ui != null) put = ui.GetComponent<Skill_Put>();

        GameObject coolUI = GameObject.FindGameObjectWithTag("CoolUI");
        if (coolUI != null) cooltimeUI = coolUI.GetComponent<CoolTimeUI>();
    }

    void OnEnable() => input.SelectSkill.Enable();
    void OnDisable() => input.SelectSkill.Disable();

    private void UsingSkill()
    {
        if (put == null || cooltimeUI == null || onSkill) return;

        int index = put.skillnumber - 1;
        if (index < 0 || index >= skills.Length) return;

        Skill_Base skill = skills[index];
        if (skill == null || !skill.CanUse()) return;
        if (PlayerManager.instance.Mana < skill.manaCost) return;

        onSkill = true;
        PlayerManager.instance.Mana -= skill.manaCost;

        // UI에 쿨타임 표시 및 스킬 고유 로직 실행
        cooltimeUI.StartCoolTime(skill.cooldownTime);
        skill.UsingSkill(); 

        StartCoroutine(CoolRoutine(skill.cooldownTime));
    }

    private IEnumerator CoolRoutine(float coolTime)
    {
        yield return new WaitForSeconds(coolTime);
        onSkill = false;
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