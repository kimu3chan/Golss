using UnityEngine;

public class RockSkill : MonoBehaviour
{
    public GameObject rockPrefab;
    public Transform throwHand;
    public Transform targetPoint; // 🔥 추가: 날아갈 위치를 직접 지정

    [Tooltip("목표 위치에 도착하는 데 걸리는 시간(초)")]
    public float travelTime = 0.7f;

    void Start()
    {
        if (targetPoint == null)
        {
            Debug.LogWarning("RockSkill: targetPoint가 설정되지 않았습니다!");
        }
    }

    public void AE_ShootRock()
    {
        if (rockPrefab == null || throwHand == null || targetPoint == null)
            return;

        GameObject rock = Instantiate(rockPrefab, throwHand.position, throwHand.rotation);

        Rigidbody rb = rock.GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("rockPrefab에 Rigidbody가 없습니다!");
            return;
        }

        // 🎯 플레이어 대신 targetPoint로 방향 계산
        Vector3 dir = (targetPoint.position - throwHand.position);

        float distance = dir.magnitude;
        dir.Normalize();

        // 🎯 distance / time = speed
        float speed = distance / travelTime;

        // 🎯 정해진 위치까지 직선 이동
        rb.linearVelocity = dir * speed;

        // 돌의 회전 제거
        rb.angularVelocity = Vector3.zero;
    }

    public void AE_EndRock()
    {
        GetComponentInParent<BossAI>().AE_SkillFinished();
    }
}