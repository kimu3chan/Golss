using UnityEngine;
using System.Collections;

public abstract class Skill_Base : MonoBehaviour
{
    [Header("Skill Info")]
    public float skillDamage = 10f;   // ✅ 이거 없어서 에러 난 거다

    [Header("Cooldown")]
    public float cooldownTime = 1f;
    public float manaCost = 1f;

    [HideInInspector] public bool isCooldown;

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

    // 스킬 시작 시 실행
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

    // ✅ 이 함수 없어서 ApplyDamage 에러 난 거다
    protected void ApplyDamage(BossAI boss, float damage)
    {
        if (boss == null) return;

        boss.TakeDamage(damage);
        Debug.Log($"Boss에게 {damage} 데미지");
    }
}