using UnityEngine;
using System.Collections;

public abstract class Skill_Base : MonoBehaviour
{
    [Header("Skill Settings")]
    public float skillDamage; 
    public float cooldownTime = 1f;
    public float manaCost = 10f;

    [HideInInspector] public bool isCooldown;

    public bool CanUse() => !isCooldown;

    public virtual void UsingSkill()
    {
        if (isCooldown) return;
        isCooldown = true;
        OnSkillStart();
        StartCoroutine(CooldownCoroutine());
    }

    protected abstract void OnSkillStart();

    // 대미지 적용 및 로그 출력 공용 함수
    protected void ApplyDamage(BossAI boss, float damage)
    {
        if (boss != null)
        {
            boss.TakeDamage(damage);
            Debug.Log($"<color=cyan>[{gameObject.name}]</color> Boss에게 {damage} 대미지!");
        }
    }

    IEnumerator CooldownCoroutine()
    {
        yield return new WaitForSeconds(cooldownTime);
        isCooldown = false;
    }
}