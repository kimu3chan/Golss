using UnityEngine;
using System.Collections;

public class Skill_1 : Skill_Base
{
    public GameObject effect;
    public AudioClip skillSound; // 시전 사운드
    private AudioSource audioSource;
    private ParticleSystem ps;
    private Transform target;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (effect != null) ps = effect.GetComponent<ParticleSystem>();
        GameObject boss = GameObject.FindGameObjectWithTag("Boss");
        if (boss != null) target = boss.transform;
    }

    protected override void OnSkillStart()
    {
        if (audioSource != null && skillSound != null) audioSource.PlayOneShot(skillSound);
        if (target == null) return;

        effect.transform.position = target.position;
        effect.SetActive(true);
        if (ps != null) ps.Play();
        StartCoroutine(DealDamageOverTime());
    }

    private IEnumerator DealDamageOverTime()
    {
        var bossScript = target.GetComponent<BossAI>();
        for (int i = 0; i < 10; i++)
        {
            ApplyDamage(bossScript, skillDamage / 10f);
            yield return new WaitForSeconds(0.3f);
        }
        effect.SetActive(false);
    }
}