using UnityEngine;

public class ShockwaveDamageSphere : MonoBehaviour
{
    public float growSpeed = 5f;
    public float maxScale = 6f;
    public float duration = 1.5f;
    public float damage = 20f;

    private float timer;
    private bool hasDamaged;

    void Awake()
    {
        // Sphere에 Kinematic Rigidbody 강제 추가 (Trigger 작동용)
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb == null)
            rb = gameObject.AddComponent<Rigidbody>();

        rb.useGravity = false;
        rb.isKinematic = true;

        // Trigger Collider 강제 확인
        Collider col = GetComponent<Collider>();
        if (col == null)
        {
            col = gameObject.AddComponent<SphereCollider>();
        }
        col.isTrigger = true;
    }

    public void ResetSphere()
    {
        timer = 0;
        hasDamaged = false;
        transform.localScale = Vector3.zero;
    }

    void Update()
    {
        timer += Time.deltaTime;

        // 크기 확장
        transform.localScale = Vector3.Lerp(
            transform.localScale,
            Vector3.one * maxScale,
            Time.deltaTime * growSpeed
        );

        // duration 후 자동 비활성화
        if (timer >= duration)
        {
            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("[Shockwave] Trigger 감지: " + other.name);

        if (hasDamaged) return;

        if (other.CompareTag("Player"))
        {
            DamageReceiver dmg = other.GetComponent<DamageReceiver>();
            if (dmg != null)
            {
                dmg.ApplyDamage(damage);
                Debug.Log($"[Shockwave] 플레이어에게 {damage} 데미지 적용됨");
            }
            else
            {
                Debug.LogWarning("[Shockwave] Player에 DamageReceiver 없음!");
            }

            hasDamaged = true;
        }
    }
}