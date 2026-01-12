using UnityEngine;

public class Skill_1 : Skill_Base
{
    public GameObject effect;
    private ParticleSystem ps;
    private Transform target;

    void Awake()
    {
        if (effect == null)
        {
            Debug.LogError("Skill_1: effect 없음");
            return;
        }

        ps = effect.GetComponent<ParticleSystem>();

        if (ps == null)
        {
            Debug.LogError("Skill_1: ParticleSystem 없음");
            return;
        }
        
        GameObject boss = GameObject.FindGameObjectWithTag("Boss");

        if (boss == null)
        {
            Debug.LogError("Skill_3: Boss 태그 없음");
            return;
        }

        target = boss.transform;

        // 시작할 때 무조건 꺼둠
        effect.SetActive(false);
    }

    protected override void OnSkillStart()
    {
        effect.transform.position = target.transform.position;
        effect.SetActive(true);
        ps.Play();
    }
}