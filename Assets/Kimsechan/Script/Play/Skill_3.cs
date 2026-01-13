using UnityEngine;
using System.Collections;
using DG.Tweening;

public class Skill_3 : Skill_Base
{
    public GameObject effect;
    private ParticleSystem ps;
    private Transform target;

    void Awake()
    {
        skillDamage = 40f; // ✅ 대미지 40 설정
        if (effect != null) ps = effect.GetComponent<ParticleSystem>();
        GameObject boss = GameObject.FindGameObjectWithTag("Boss");
        if (boss != null) target = boss.transform;
        if (effect != null) effect.SetActive(false);
    }

    protected override void OnSkillStart()
    {
        if (target == null) return;

        effect.transform.position = transform.position;
        effect.SetActive(true);
        if (ps != null) ps.Play();
        
        effect.transform.DOMove(target.position, 1.5f)
            .SetEase(Ease.InQuint)
            .OnComplete(() => {
                var bossScript = target.GetComponent<BossAI>();
                ApplyDamage(bossScript, skillDamage); // ✅ 도착 시 대미지 및 로그 출력
                effect.SetActive(false);
            });
    }
}