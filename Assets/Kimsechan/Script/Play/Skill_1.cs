using UnityEngine;
using System.Collections;

public class Skill_1 : Skill_Base
{
    public GameObject effect;
    [SerializeField] private float duration = 3f;
    [SerializeField] private int ticks = 10;

    private ParticleSystem ps;
    private Transform target;

    void Awake()
    {
        skillDamage = 30f; // ✅ 총 대미지 30 설정
        if (effect != null) ps = effect.GetComponent<ParticleSystem>();
        GameObject boss = GameObject.FindGameObjectWithTag("Boss");
        if (boss != null) target = boss.transform;
        if (effect != null) effect.SetActive(false);
    }

    protected override void OnSkillStart()
    {
        if (target == null) return;
        effect.transform.position = target.position;
        effect.SetActive(true);
        if (ps != null) ps.Play();
        StartCoroutine(DealDamageOverTime());
    }

    private IEnumerator DealDamageOverTime()
    {
        var bossScript = target.GetComponent<BossAI>();
        if (bossScript == null) yield break;

        float tickDamage = skillDamage / ticks; // 30 / 10 = 3씩 들어감
        float tickInterval = duration / ticks;

        for (int i = 0; i < ticks; i++)
        {
            ApplyDamage(bossScript, tickDamage); // ✅ 대미지 및 로그 출력
            yield return new WaitForSeconds(tickInterval);
        }
        effect.SetActive(false);
    }
}