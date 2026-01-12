using UnityEngine;
using UnityEngine.InputSystem;

public class Skill_Put : MonoBehaviour,
    Select_Skill_Action.ISelectSkillActions
{
    private Skill_Select skillSelect;
    private Select_Skill_Action input;

    private bool inputLocked;
    [HideInInspector] public int skillnumber = 0;
    [HideInInspector] public bool skillPressed;

    void Awake()
    {
        skillSelect = GetComponent<Skill_Select>();

        input = new Select_Skill_Action();
        input.SelectSkill.AddCallbacks(this);
    }

    void OnEnable() { input.SelectSkill.Enable(); }
    void OnDisable() { input.SelectSkill.Disable(); }

    public void OnSkillSelect(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        if (!skillSelect.onSelect) return;
        if (inputLocked) return;

        inputLocked = true;

        skillnumber = int.Parse(context.control.name);
        skillPressed = true;   // ⭐ 핵심

        Put_Skill();
        Invoke(nameof(UnlockInput), 0.5f);
    }

    public void OnUsingSkill(InputAction.CallbackContext context)
    {
        // 여기서 스킬사용을 하지않아서 구현하지 않음
    }

    public void OnSelect(InputAction.CallbackContext context)
    {
        if (!skillSelect.onSelect)
        {
            skillSelect.SkillSelect();
        }
        else
        {
            skillSelect.SkillSelectReload();;
        }
    }

    void Put_Skill()
    {
        Debug.Log("스킬 배치 실행");
        // 실제 스킬 배치 로직 여기
    }

    void UnlockInput()
    {
        inputLocked = false;
    }
}