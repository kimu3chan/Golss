using UnityEngine;

public class RockDamage : MonoBehaviour
{
    [Header("Rock Damage Settings")]
    public float damage = 25f;
    public bool destroyOnHit = false;

    [Header("Effect Settings")]
    public GameObject impactDustEffect; // 충돌 시 나오는 먼지 이펙트

    private bool hasDamaged = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hasDamaged) return;

        if (other.CompareTag("Player"))
        {
            DamageReceiver dmg = other.GetComponent<DamageReceiver>();
            if (dmg != null)
            {
                dmg.ApplyDamage(damage);
                Debug.Log($"Rock → Player Hit! Damage: {damage}");
                destroyOnHit = true;
            }

            // 먼지 이펙트 생성 및 2초 후 자동 파괴
            if (impactDustEffect != null)
            {
                // 충돌 위치를 가져오기 위해 transform.position 사용
                GameObject dust = Instantiate(impactDustEffect, transform.position, Quaternion.identity);
                Destroy(dust, 2f); // 2초 후 파괴
            }

            hasDamaged = true;

            if (destroyOnHit)
            {
                Destroy(gameObject);
            }
        }
    }
}