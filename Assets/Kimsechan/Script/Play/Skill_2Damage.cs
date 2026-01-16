using UnityEngine;
using System.Collections;

public class Skill_2Damage : MonoBehaviour
{
    private float damage;
    private Collider col;
    private bool hasHit;

    public void Init(float skillDamage)
    {
        damage = skillDamage;
    }

    private void Awake()
    {
        col = GetComponent<Collider>();
        if (col != null)
            col.enabled = false;
    }

    private void OnEnable()
    {
        hasHit = false;
        StartCoroutine(EnableColliderAfterDelay());
    }

    IEnumerator EnableColliderAfterDelay()
    {
        yield return new WaitForSeconds(0.25f); // 네가 말한 타이밍
        if (col != null)
            col.enabled = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasHit) return;
        if (!other.CompareTag("Boss")) return;

        hasHit = true;
        
        BossAI boss = other.GetComponent<BossAI>();
        if (boss != null)
            boss.TakeDamage(damage);
    }
}