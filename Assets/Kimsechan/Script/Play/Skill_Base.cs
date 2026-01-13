using UnityEngine;
using System.Collections;

public abstract class Skill_Base : MonoBehaviour
{
    [Header("Cooldown")]
    public float cooldownTime = 1f;
    public float manaCost = 1f;

    [HideInInspector]public bool isCooldown;

    public bool CanUse()
    {
        return !isCooldown;
    }

    public virtual void UsingSkill()
    {
        if (isCooldown)
            return;

        isCooldown = true;
        OnSkillStart();
        StartCoroutine(CooldownCoroutine());
    }

    // 스킬 시작 시 실행 (이펙트, 데미지 등)
    protected abstract void OnSkillStart();

    IEnumerator CooldownCoroutine()
    {
        yield return new WaitForSeconds(cooldownTime);
        ResetCooldown();
    }

    protected void ResetCooldown()
    {
        isCooldown = false;
        Debug.Log("Cooldown End");
    }
}