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
        StartCoroutine(DisableColliderSafety());
    }

    IEnumerator DisableColliderSafety()
    {
        yield return new WaitForSeconds(0.2f);
        grabCollider.enabled = false;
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

    // ========================================
    // 던지는 함수 (CharacterController.Move 사용)
    // ========================================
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

        StartCoroutine(ThrowMove(targetPos));

        caught = false;
        isThrown = true;
        isFalling = true;
    }

    // 던지는 동안 CC.Move 사용 (절대 뚫리지 않음)
    IEnumerator ThrowMove(Vector3 targetPos)
    {
        float duration = 0.5f;
        float timer = 0f;

        if (playerCC != null)
            playerCC.enabled = true;

        Vector3 start = player.position;

        while (timer < duration)
        {
            timer += Time.deltaTime;

            // 진행 방향
            Vector3 dir = (targetPos - player.position).normalized;

            // 직선 이동
            playerCC.Move(dir * (20f * Time.deltaTime)); // 속도 조절

            // 수동 중력
            playerCC.Move(Vector3.down * 10f * Time.deltaTime);

            yield return null;
        }

        // 착지 체크 및 스냅
        StartCoroutine(LandCheck());
    }

    // ========================================
    // 착지 체크: Terrain 100% 관통 방지
    // ========================================
    IEnumerator LandCheck()
    {
        while (isFalling)
        {
            if (Physics.Raycast(player.position + Vector3.up * 1f, Vector3.down, out RaycastHit hit, 5f))
            {
                if (hit.distance < 1.2f)
                {
                    // 정확한 위치로 스냅
                    Vector3 snap = hit.point;
                    snap.y += 0.1f;
                    player.position = snap;

                    damageReceiver?.ApplyDamage(throwDamage);

                    if (landingDustEffect != null)
                    {
                        GameObject dust = Instantiate(landingDustEffect, hit.point, Quaternion.identity);
                        Destroy(dust, 2f);
                    }

                    isFalling = false;
                    isThrown = false;

                    ai.AE_SkillFinished();
                    yield break;
                }
            }

            yield return null;
        }
    }

    public void AE_EndGrab()
    {
        grabCollider.enabled = false;

        if (!isThrown)
            ai.AE_SkillFinished();
    }

    public bool IsCaught()
    {
        return caught;
    }
}
