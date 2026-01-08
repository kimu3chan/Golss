using UnityEngine;
using System.Collections;

public class ShockWaveSkill : MonoBehaviour
{
    [Header("Shockwave Settings")]
    public GameObject shockwavePrefab;  // 생성될 충격파
    public Transform handPoint;          // 내려치는 손 위치
    public float damageRange = 5f;       // 충격파 범위
    public float damage = 20f;           // 데미지

    private BossAI ai;
    private Transform player;

    void Start()
    {
        ai = GetComponent<BossAI>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    // -------------------------
    // 애니메이션 이벤트 1: 충격파 생성
    // -------------------------
    public void AE_SpawnShockwave()
    {
        if (shockwavePrefab == null || handPoint == null) return;

        // 충격파 생성
        GameObject shockwave = Instantiate(shockwavePrefab, handPoint.position, Quaternion.identity);

        // 충격파 범위 계산 후 플레이어에게 데미지
        float dist = Vector3.Distance(player.position, handPoint.position);
        if (dist <= damageRange)
        {
            
        }

        // 자동 삭제 (2초 후)
        Destroy(shockwave, 2f);
    }

    // -------------------------
    // 애니메이션 이벤트 2: 스킬 종료
    // -------------------------
    public void AE_EndShockwave()
    {
        ai.AE_SkillFinished();
    }
}