using UnityEngine;
using System.Collections;

public class DummyTarget : MonoBehaviour
{
    private Animator animator;

    [Header("Hit Control")]
    public float hitCooldown = 0.3f;
    private bool isHit = false;

    [Header("Hit Effect")]
    public float hitFlashTime = 0.15f;
    private Renderer rend;
    private Color originalColor;
    private Coroutine flashCoroutine;

    [Header("Knockback")]
    public float knockbackDistance = 0.8f;
    public float knockbackDuration = 0.15f;

    [Header("Return")]
    public float returnDelay = 8f;

    private Rigidbody rb;
    private Vector3 startPos;
    private Coroutine knockbackCoroutine;
    private Coroutine returnCoroutine;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        startPos = transform.position;
        rb.constraints = RigidbodyConstraints.FreezeRotation;

        rend = GetComponentInChildren<Renderer>();
        originalColor = rend.material.color;

        animator = GetComponent<Animator>();
    }

    // ================================
    // 🔥 핵심 추가 부분 (스킬 대응)
    // ================================
    private void OnTriggerEnter(Collider other)
    {
        // Boss 본인이 Boss 태그라면 무한 충돌 방지
        if (other.CompareTag("Boss"))
            return;

        // 이미 맞는 중이면 무시
        if (isHit)
            return;

        // 스킬 / 공격 오브젝트는 보통 Trigger임
        if (!other.isTrigger)
            return;

        Vector3 dir = transform.position - other.transform.position;
        dir.y = 0f;

        if (dir.sqrMagnitude < 0.01f)
            return;

        dir.Normalize();

        ApplyHit(dir);
    }

    // ================================
    // 기존 OnHit → 내부 공용 처리로 변경
    // ================================
    public void OnHit()
    {
        Transform cam = Camera.main.transform;
        Vector3 dir = cam.forward;
        dir.y = 0f;
        dir.Normalize();

        ApplyHit(dir);
    }

    // ================================
    // 🔥 평타 / 스킬 공용 히트 처리
    // ================================
    private void ApplyHit(Vector3 dir)
    {
        if (isHit)
            return;

        isHit = true;
        StartCoroutine(HitCooldown());

        if (animator != null)
            animator.SetTrigger("OnHit");

        if (flashCoroutine != null)
            StopCoroutine(flashCoroutine);
        flashCoroutine = StartCoroutine(HitFlash());

        if (knockbackCoroutine != null)
            StopCoroutine(knockbackCoroutine);
        if (returnCoroutine != null)
            StopCoroutine(returnCoroutine);

        knockbackCoroutine = StartCoroutine(Knockback(dir));
    }

    IEnumerator Knockback(Vector3 dir)
    {
        rb.isKinematic = true;

        Vector3 start = transform.position;
        Vector3 target = start + dir * knockbackDistance;

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / knockbackDuration;
            transform.position = Vector3.Lerp(start, target, t);
            yield return null;
        }

        rb.isKinematic = false;
        rb.linearVelocity = Vector3.zero;

        returnCoroutine = StartCoroutine(ReturnAfterDelay());
    }

    IEnumerator HitFlash()
    {
        rend.material.color = Color.red;
        yield return new WaitForSeconds(hitFlashTime);
        rend.material.color = originalColor;
    }

    IEnumerator ReturnAfterDelay()
    {
        yield return new WaitForSeconds(returnDelay);
        rb.linearVelocity = Vector3.zero;
        transform.position = startPos;
    }

    IEnumerator HitCooldown()
    {
        yield return new WaitForSeconds(hitCooldown);
        isHit = false;
    }
}
