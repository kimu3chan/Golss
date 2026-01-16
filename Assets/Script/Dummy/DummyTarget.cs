using UnityEngine;
using System.Collections;

public class DummyTarget : MonoBehaviour
{
    private Animator animator;

    [Header("Hit Effect")]
    public float hitFlashTime = 0.15f;
    public float hitInterval = 0.8f;   // Skill 1 (DOT) 간격
    public float invincibleTime = 0.5f; // 맞고 난 후 무적 시간

    private float lastDotHitTime;
    private bool isInvincible = false;  // 무적 상태 체크

    private Renderer rend;
    private Color originalColor;
    private Coroutine flashCoroutine;

    [Header("Knockback")]
    public float knockbackDistance = 0.8f;
    public float knockbackDuration = 0.15f;

    private Rigidbody rb;

    [Header("Sound")]
    public AudioSource audioSource;       // 허수아비 오디오
    public AudioClip normalHitSound;      // 평타 소리
    public AudioClip skill1HitSound;      // 스킬 1 DOT 소리
    public AudioClip skill2HitSound;      // 스킬 2 소리

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotation;

        rend = GetComponentInChildren<Renderer>();
        originalColor = rend.material.color;

        animator = GetComponent<Animator>();

        // AudioSource가 없으면 자동 생성
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    // =================================================
    // 🔥 Skill 1 (DOT) 전용
    // =================================================
    private void OnTriggerStay(Collider other)
    {
        if (!other.isTrigger || isInvincible)
            return;

        if (Time.time - lastDotHitTime < hitInterval)
            return;

        lastDotHitTime = Time.time;
        PlayHitEffect(false, Vector3.zero, skill1HitSound);
    }

    // =================================================
    // 🔥 Skill 2 (BoxCollider / Cone / One Shot)
    // =================================================
    private void OnTriggerEnter(Collider other)
    {
        if (!other.isTrigger || isInvincible)
            return;

        Vector3 dir = transform.position - other.transform.position;
        dir.y = 0f;

        if (dir.sqrMagnitude < 0.001f)
            return;

        dir.Normalize();
        PlayHitEffect(true, dir, skill2HitSound);
    }

    // =================================================
    // 🔥 평타 (카메라 기준)
    // =================================================
    public void OnHit()
    {
        if (isInvincible)
            return;

        Vector3 dir = Camera.main.transform.forward;
        dir.y = 0f;
        dir.Normalize();

        PlayHitEffect(true, dir, normalHitSound);
    }

    // =================================================
    // 공용 히트 처리
    // =================================================
    private void PlayHitEffect(bool knockback, Vector3 dir, AudioClip clip)
    {
        // 무적 시작
        StartCoroutine(StartInvincible());

        // 애니메이션
        if (animator != null)
        {
            animator.ResetTrigger("OnHit");
            animator.SetTrigger("OnHit");
        }

        // 빨개짐
        if (flashCoroutine != null)
            StopCoroutine(flashCoroutine);

        flashCoroutine = StartCoroutine(HitFlash());

        // 넉백
        if (knockback)
            StartCoroutine(Knockback(dir));

        // 🔊 소리 재생
        if (clip != null && audioSource != null)
            audioSource.PlayOneShot(clip);

        // 애니메이션 빨리 종료
        StartCoroutine(StopHitAnimationEarly());
    }

    // =================================================
    // 무적 상태 코루틴
    // =================================================
    private IEnumerator StartInvincible()
    {
        isInvincible = true;
        yield return new WaitForSeconds(invincibleTime);
        isInvincible = false;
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
    }

    IEnumerator HitFlash()
    {
        rend.material.color = Color.red;
        yield return new WaitForSeconds(hitFlashTime);
        rend.material.color = originalColor;
    }

    IEnumerator StopHitAnimationEarly()
    {
        yield return new WaitForSeconds(hitFlashTime);
        animator.Play("Idle", 0, 0f);
    }
}
