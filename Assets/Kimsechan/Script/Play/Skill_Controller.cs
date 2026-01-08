using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Skill_Controller : MonoBehaviour,
    Select_Skill_Action.IPlayerSkillActions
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
        input.PlayerSkill.AddCallbacks(this);

        // UI 자동 탐색 (Input보다 먼저 확보)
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

        // 이펙트 초기 비활성화
        if (effect != null)
            effect.SetActive(false);
        else
            Debug.LogError("Skill_Controller: effect가 할당되지 않음");
    }

    void OnEnable()
    {
        input.PlayerSkill.Enable();
    }

    void OnDisable()
    {
        input.PlayerSkill.Disable();
    }

    #endregion

    #region Input Callback

    public void OnUsingSkill(InputAction.CallbackContext context)
    {
        if (!context.performed)
            return;

        // 필수 참조 체크
        if (put == null || cooltimeUI == null)
            return;

        if (onSkill)
            return;

        int index = put.skillnumber - 1;

        if (index < 0 || index >= skills.Length)
            return;

        Skill_Base skill = skills[index];

        if (skill == null)
            return;

        if (!skill.CanUse())
            return;

        // 스킬 사용 시작
        onSkill = true;

        // 이펙트 처리
        if (effect != null)
        {
            effect.transform.position = transform.position;
            effect.SetActive(true);
        }

        // 쿨타임 UI
        cooltimeUI.StartCoolTime(skill.cooldownTime);

        // 스킬 실행
        skill.UsingSkill();

        // 쿨타임 처리
        StartCoroutine(CoolRoutine(skill.cooldownTime));
    }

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

    /// <summary>
    /// 스킬 하나라도 사용 가능하면 true
    /// </summary>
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
