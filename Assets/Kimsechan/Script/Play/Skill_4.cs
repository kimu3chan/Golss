using System.Collections;
using UnityEngine;

public class Skill_4 : Skill_Base
{
    public GameObject effect;
    private ParticleSystem ps;

    void Awake()
    {
        if (effect == null)
        {
            Debug.LogError("Skill_4: effect 없음");
            return;
        }

        ps = effect.GetComponent<ParticleSystem>();

        if (ps == null)
        {
            Debug.LogError("Skill_4: ParticleSystem 없음");
            return;
        }

        // 시작할 때 무조건 꺼둠
        effect.SetActive(false);
    }

    protected override void OnSkillStart()
    {
        effect.SetActive(true);
        ps.Play();
    }
}