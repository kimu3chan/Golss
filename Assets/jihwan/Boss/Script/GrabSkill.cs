using System.Collections;
using UnityEngine;

public class GrabSkill : MonoBehaviour
{
    [Header("Grab Settings")]
    public Transform grabPoint;
    public Transform throwPoint;
    public Collider grabCollider;

    [Header("Damage Settings")]
    public float grabDamage = 10f;
    public float throwDamage = 20f;

    [Header("Effect Settings")]
    public GameObject landingDustEffect;

    private Transform player;
    private CharacterController playerCC;
    private DamageReceiver damageReceiver;

    private bool caught = false;
    private bool isThrown = false;
    private bool isFalling = false;

    private BossAI ai;

    void Start()
    {
        ai = GetComponent<BossAI>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
        playerCC = player.GetComponent<CharacterController>();
        damageReceiver = player.GetComponent<DamageReceiver>();
        grabCollider.enabled = false;
    }

    public void AE_StartGrab()
    {
        caught = false;
        isThrown = false;
        isFalling = false;
        grabCollider.enabled = false;
    }

    public void AE_EnableGrab()
    {
        grabCollider.enabled = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!grabCollider.enabled || caught) return;
        if (!other.CompareTag("Player")) return;

        caught = true;
        damageReceiver?.ApplyDamage(grabDamage);

        if (playerCC != null) playerCC.enabled = false;

        player.SetParent(grabPoint);
        player.localPosition = Vector3.zero;
    }

    public void AE_MoveToRightHand()
    {
        if (!caught) return;

        player.SetParent(throwPoint);
        player.localPosition = Vector3.zero;
    }

    public void AE_Throw()
    {
        if (!caught)
        {
            ai.AE_SkillFinished();
            return;
        }

        player.SetParent(null);

        Vector3 forward = transform.forward;
        forward.y = 0;
        forward.Normalize();

        Vector3 targetPos = transform.position + forward * 10f;
        targetPos.y = player.position.y;

        StartCoroutine(SmoothThrow(player, targetPos, 0.5f));

        grabCollider.enabled = false;
        isThrown = true;
        caught = false;
        isFalling = true;
    }

    IEnumerator SmoothThrow(Transform target, Vector3 targetPos, float duration)
    {
        Vector3 start = target.position;
        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;
            t = t * t * (3f - 2f * t);

            target.position = Vector3.Lerp(start, targetPos, t);
            yield return null;
        }

        // ❌ CC를 여기서 켜면 충돌이 망가져서 삭제함
        // CC는 바닥에 닿은 후에만 다시 활성화
    }

    void Update()
    {
        if (isFalling)
        {
            // 플레이어에게 수동 중력 적용 (CharacterController 꺼져있으니까)
            player.position += Vector3.down * 20f * Time.deltaTime;

            if (Physics.Raycast(player.position, Vector3.down, out RaycastHit hit, 1.0f))
            {
                if (hit.distance < 0.2f)
                {
                    // 착지 처리
                    damageReceiver?.ApplyDamage(throwDamage);

                    if (landingDustEffect != null)
                    {
                        Instantiate(landingDustEffect, hit.point, Quaternion.identity);
                    }

                    // 정확한 바닥 위치로 스냅
                    Vector3 snap = player.position;
                    snap.y = hit.point.y;
                    player.position = snap;

                    // 착지 후 CharacterController 활성화
                    if (playerCC != null)
                        playerCC.enabled = true;

                    isFalling = false;
                    isThrown = false;
                    ai.AE_SkillFinished();
                }
            }
        }
    }

    public void AE_EndGrab()
    {
        grabCollider.enabled = false;

        if (!isThrown)
            ai.AE_SkillFinished();

        Destroy(landingDustEffect);
    }

    public bool IsCaught()
    {
        return caught;
    }
}
