using UnityEngine;

public class ShockWaveSkill : MonoBehaviour
{
    public GameObject shockwaveEffect;        
    public GameObject damageSphereEffect;     
    public GameObject dustEffectPrefab;       // 먼지 이펙트
    public Transform handPoint;

    private BossAI ai;

    void Start()
    {
        ai = GetComponent<BossAI>();

        if (shockwaveEffect) shockwaveEffect.SetActive(false);
        if (damageSphereEffect) damageSphereEffect.SetActive(false);
    }

    public void AE_SpawnShockwave()
    {
        Debug.Log("▶ AE_SpawnShockwave 호출됨");

        if (!handPoint)
        {
            Debug.LogError("❌ handPoint 없음!");
            return;
        }

        // 1) Shockwave 이펙트 켜기
        if (shockwaveEffect)
        {
            shockwaveEffect.transform.SetPositionAndRotation(handPoint.position, handPoint.rotation);
            shockwaveEffect.SetActive(true);
        }

        // 2) Damage Sphere 켜기 & 초기화
        if (damageSphereEffect)
        {
            damageSphereEffect.transform.SetPositionAndRotation(handPoint.position, handPoint.rotation);
            damageSphereEffect.SetActive(true);
            damageSphereEffect.transform.localScale = Vector3.zero;

            ShockwaveDamageSphere dmg = damageSphereEffect.GetComponent<ShockwaveDamageSphere>();
            if (dmg != null)
                dmg.ResetSphere();
        }

        // 3) DustEffect 생성 및 자동 파괴
        if (dustEffectPrefab)
        {
            GameObject dust = Instantiate(dustEffectPrefab, handPoint.position, handPoint.rotation);
            dust.SetActive(true);
            Destroy(dust, 2f); // 2초 후 자동 파괴
            Debug.Log("✔ DustEffect 생성됨 @ handPoint");
        }
        else
        {
            Debug.LogWarning("⚠ dustEffectPrefab 연결 안됨");
        }
    }

    public void AE_EndShockwave()
    {
        if (shockwaveEffect) shockwaveEffect.SetActive(false);
        if (damageSphereEffect) damageSphereEffect.SetActive(false);

        ai.AE_SkillFinished();
    }
}
