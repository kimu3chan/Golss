using UnityEngine;
using System.Collections;

public class GrabSkill : MonoBehaviour
{
    public Transform grabPoint;
    public Transform throwPoint;
    public Collider grabCollider;

    private Transform player;
    private Rigidbody playerRb;
    private bool caught = false;

    private BossAI ai;

    void Start()
    {
        ai = GetComponent<BossAI>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
        playerRb = player.GetComponent<Rigidbody>();

        grabCollider.enabled = false;
    }

    public void AE_StartGrab()
    {
        caught = false;
        grabCollider.enabled = false;
    }

    public void AE_EnableGrab()
    {
        grabCollider.enabled = true;
        caught = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!grabCollider.enabled || caught) return;

        if (other.CompareTag("Player"))
        {
            caught = true;

            playerRb.isKinematic = true;
            player.SetParent(grabPoint);
            player.localPosition = Vector3.zero;
        }
    }

    public void AE_MoveToRightHand()
    {
        if (!caught) return;

        player.SetParent(throwPoint);
        player.localPosition = Vector3.zero;
    }

    // ----------------------------
    // 5) 부드럽게 던지기
    // ----------------------------
    public void AE_Throw()
    {
        if (!caught) return;

        player.SetParent(null);
        playerRb.isKinematic = true; // 이동 중 물리 영향 받지 않도록

        Vector3 forward = transform.forward;
        forward.y = 0;
        forward.Normalize();

        float distance = 10f;
        Vector3 targetPosition = transform.position + forward * distance;
        targetPosition.y = 0;

        StartCoroutine(SmoothThrow(player, targetPosition, 0.6f));

        caught = false;
        grabCollider.enabled = false;
    }

    IEnumerator SmoothThrow(Transform target, Vector3 targetPos, float duration)
    {
        Vector3 startPos = target.position;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            // 부드럽게 ease-out 곡선
            t = t * t * (3f - 2f * t);

            target.position = Vector3.Lerp(startPos, targetPos, t);
            yield return null;
        }

        // 던지기 끝나면 다시 물리 적용
        playerRb.isKinematic = false;
    }

    public void AE_EndGrab()
    {
        grabCollider.enabled = false;
        ai.AE_SkillFinished();
    }
}
