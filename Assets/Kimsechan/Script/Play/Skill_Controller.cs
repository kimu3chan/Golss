using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Skill_Controller : MonoBehaviour,
    Select_Skill_Action.ISelectSkillActions
{
    [Header("Skill")]
    public Skill_Base[] skills;

    [Header("Effect")]
    public GameObject effect;

    [Header("UI (Auto Find)")]
    [HideInInspector] public Skill_Put put;
    [HideInInspector] public CoolTimeUI cooltimeUI;

    private Select_Skill_Action input;
    private bool onSkill = false;

    #region Unity LifeCycle

    void Awake()
    {
        // Input 생성
        input = new Select_Skill_Action();
        input.SelectSkill.AddCallbacks(this);   // ✅ 수정

        // UI 자동 탐색
        GameObject ui = GameObject.FindGameObjectWithTag("SelectUI");
        if (ui != null)
            put = ui.GetComponent<Skill_Put>();
        else
            Debug.LogError("SelectUI 태그 오브젝트 없음");

        GameObject coolUI = GameObject.FindGameObjectWithTag("CoolUI");
        if (coolUI != null)
            cooltimeUI = coolUI.GetComponent<CoolTimeUI>();
        else
            Debug.LogError("CoolUI 태그 오브젝트 없음");

        if (effect != null)
            effect.SetActive(false);
    }

    void OnEnable()
    {
        input.SelectSkill.Enable();   // ✅ 수정
    }

    void OnDisable()
    {
        input.SelectSkill.Disable();  // ✅ 수정
    }

    #endregion

    #region Input Callback

    /// <summary>
    /// 마우스 우클릭 - 스킬 사용
    /// </summary>
    public void OnUsingSkill(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        if (put == null || cooltimeUI == null) return;
        if (onSkill) return;

        int index = put.skillnumber - 1;
        if (index < 0 || index >= skills.Length) return;

        Skill_Base skill = skills[index];
        if (skill == null) return;
        if (!skill.CanUse()) return;
        if (PlayerManager.instance.Mana < skill.manaCost) return;

        onSkill = true;
        PlayerManager.instance.Mana -= skill.manaCost;

        if (effect != null)
        {
            effect.transform.position =
                transform.position + new Vector3(0, -0.5f, 0);
            effect.SetActive(true);
        }

        cooltimeUI.StartCoolTime(skill.cooldownTime);
        skill.UsingSkill();

        StartCoroutine(CoolRoutine(skill.cooldownTime));
    }

    // ✅ 인터페이스 때문에 "존재만" 필요 (사용 안 함)
    public void OnSkillSelect(InputAction.CallbackContext context) { }
    public void OnSelect(InputAction.CallbackContext context) { }

    #endregion

    #region CoolTime

    private IEnumerator CoolRoutine(float coolTime)
    {
        yield return new WaitForSeconds(coolTime);

        if (effect != null)
            effect.SetActive(false);

        onSkill = false;
    }

    #endregion

    #region Utility

    public bool CanUsing()
    {
        for (int i = 0; i < skills.Length; i++)
        {
            if (skills[i] != null && skills[i].CanUse())
                return true;
        }
        return false;
    }

    #endregion
}
