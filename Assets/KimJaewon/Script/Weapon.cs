using UnityEngine;
using System.Collections.Generic;

public class Weapon : MonoBehaviour
{
    [SerializeField] private float damage = 10f;
    [SerializeField] private float manaRestoreAmount = 10f; 

    private Collider _col;
    private HashSet<GameObject> hitTargets = new HashSet<GameObject>();

    void Awake()
    {
        _col = GetComponent<Collider>();
        if (_col != null) _col.isTrigger = true; 
        _col.enabled = false;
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
        
        // 1. 마나 회복
        if (PlayerManager.instance != null)
        {
            PlayerManager.instance.Mana += manaRestoreAmount; 
        }

        // 2. 보스 대미지 전달 및 콘솔 출력
        BossAI boss = other.GetComponent<BossAI>();
        if (boss != null)
        {
            boss.TakeDamage(damage);
            Debug.Log($"<color=yellow>[기본공격]</color> Boss에게 {damage} 대미지! (마나 {manaRestoreAmount} 회복)");
        }
    }
}