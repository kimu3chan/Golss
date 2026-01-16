using UnityEngine;
using System.Collections.Generic;

public class Weapon : MonoBehaviour
{
    [SerializeField] private float damage = 10f;
    [SerializeField] private float manaRestoreAmount = 10f; 
    [SerializeField] private GameObject hiteffect;
    [Header("사운드 설정")]
    [SerializeField] private AudioSource audioSource; // 무기에 달린 오디오 소스
    [SerializeField] private AudioClip hitSound;      // 적중 시 효과음

    private Collider _col;
    private HashSet<GameObject> hitTargets = new HashSet<GameObject>();

    void Awake()
    {
        _col = GetComponent<Collider>();
        if (_col != null) _col.isTrigger = true; 
        _col.enabled = false;

        // 오디오 소스가 없을 경우 자동 할당 시도
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
    }

    public void EnableWeapon() 
    {
        hitTargets.Clear();
        if (_col != null) _col.isTrigger = true;
        if (_col != null) _col.enabled = true;
    }

    public void DisableWeapon()
    {
        if (_col != null) _col.enabled = false;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Boss")) return;
        if (hitTargets.Contains(other.gameObject)) return;

        hitTargets.Add(other.gameObject);

        // 마나 회복
        if (PlayerManager.instance != null)
            PlayerManager.instance.Mana += manaRestoreAmount;

        // 히트 이펙트 (맞은 적 기준)
        if (hiteffect != null)
        {
            Vector3 hitPoint = other.ClosestPoint(transform.position);
            hiteffect.transform.position = hitPoint;
            hiteffect.SetActive(true);
        }

        // 보스 대미지
        BossAI boss = other.GetComponent<BossAI>();
        if (boss != null)
        {
            boss.TakeDamage(damage);
            PlayHitSound();
        }
    }

    private void PlayHitSound()
    {
        if (audioSource != null && hitSound != null)
        {
            // 타격감을 위해 피치를 미세하게 랜덤 변조
            audioSource.pitch = Random.Range(0.9f, 1.1f);
            audioSource.PlayOneShot(hitSound);
        }
    }
}