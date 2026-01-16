using UnityEngine;
using System.Collections;
using DG.Tweening;

public class Skill_3 : Skill_Base
{
    public GameObject effect;
    public AudioClip launchSound; // 발사음
    public AudioClip hitSound;    // 타격음
    
    [Header("위치 보정")]
    public float startHeightOffset = 1.0f; // 캐릭터에서 발사되는 높이
    public float targetHeightOffset = 1.0f; // 보스의 피격 높이 (보통 가슴 높이)

    private AudioSource audioSource;
    private ParticleSystem ps;
    private Transform target;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (effect != null) ps = effect.GetComponent<ParticleSystem>();
        
        // 보스 태그로 타겟 설정
        GameObject boss = GameObject.FindGameObjectWithTag("Boss");
        if (boss != null) target = boss.transform;
    }

    protected override void OnSkillStart()
    {
        if (target == null) return;

        // 발사음 재생
        if (audioSource != null && launchSound != null) 
            audioSource.PlayOneShot(launchSound);

        // 1. 발사 위치 설정 (캐릭터 위치 + 위쪽 오프셋)
        Vector3 startPos = transform.position + Vector3.up * startHeightOffset;
        effect.transform.position = startPos;
        
        effect.SetActive(true);
        if (ps != null) ps.Play();
        
        // 2. 목표 위치 설정 (보스 위치 + 위쪽 오프셋)
        Vector3 targetPos = target.position + Vector3.up * targetHeightOffset;

        // 타겟 방향을 바라보게 설정 (필요 시)
        effect.transform.LookAt(targetPos);
        
        // DOTween 이동
        effect.transform.DOMove(targetPos, 1.5f)
            .SetEase(Ease.InQuint)
            .OnComplete(() => {
                // 대미지 적용
                ApplyDamage(target.GetComponent<BossAI>(), skillDamage);
                
                // 타격음 재생
                if (audioSource != null && hitSound != null) 
                    audioSource.PlayOneShot(hitSound);
                
                // 이펙트 비활성화
                effect.SetActive(false);
            });
    }
}