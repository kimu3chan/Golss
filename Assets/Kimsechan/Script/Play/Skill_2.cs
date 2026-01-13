using UnityEngine;

public class Skill_2 : Skill_Base
{
    public GameObject effect;
    private ParticleSystem ps;
    private Transform target;

    void Awake()
    {
        if (effect == null)
        {
            Debug.LogError("Skill_2: effect 없음");
            return;
        }

        ps = effect.GetComponent<ParticleSystem>();

        if (ps == null)
        {
            Debug.LogError("Skill_2: ParticleSystem 없음");
            return;
        }
        
        GameObject boss = GameObject.FindGameObjectWithTag("Boss");

        if (boss == null)
        {
            Debug.LogError("Skill_2: Boss 태그 없음");
            return;
        }

        target = boss.transform;

        // 시작할 때 무조건 꺼둠
        effect.SetActive(false);
    }

    protected override void OnSkillStart()
    {
        effect.transform.position = transform.position;
        
        Vector3 dir = transform.forward;
        effect.transform.rotation = Quaternion.LookRotation(dir);
        effect.SetActive(true);
        ps.Play(); 
    }

    void OnParticleSystemStopped()
    {
        effect.SetActive(false);
        ResetCooldown();
    }
}