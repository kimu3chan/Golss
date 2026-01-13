using UnityEngine;
using System.Collections;

public class Skill_2 : Skill_Base
{
    public GameObject effect;
    private ParticleSystem ps;
    private Transform target;

    void Awake()
    {
        skillDamage = 20f; // ✅ 대미지 20 설정
        if (effect != null) ps = effect.GetComponent<ParticleSystem>();
        GameObject boss = GameObject.FindGameObjectWithTag("Boss");
        if (boss != null) target = boss.transform;
        if (effect != null) effect.SetActive(false);
    }

    protected override void OnSkillStart()
    {
        effect.transform.position = transform.position;
        effect.transform.rotation = Quaternion.LookRotation(transform.forward);
        effect.SetActive(true);
        if (ps != null) ps.Play(); 

        if (target != null)
        {
            var bossScript = target.GetComponent<BossAI>();
            ApplyDamage(bossScript, skillDamage); // ✅ 대미지 및 로그 출력
        }
    }
}