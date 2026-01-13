using UnityEngine;
using System.Collections.Generic;

public class Weapon : MonoBehaviour
{
    private Collider _weaponCollider;
    private List<GameObject> _alreadyHitEnemies = new List<GameObject>();

    void Awake()
    {
        _weaponCollider = GetComponent<Collider>();
        StopAttack(); 
    }

    public void StartAttack()
    {
        _alreadyHitEnemies.Clear(); // 새로운 공격 시 명단 초기화
        if (_weaponCollider != null)
        {
            Debug.Log("Collider On");
            _weaponCollider.enabled = true;
        }
    }

    public void StopAttack()
    {
        if (_weaponCollider != null)
        {
            Debug.Log("Collider Off");
            _weaponCollider.enabled = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            // 1회 공격당 1번만 타격하도록 리스트 체크
            if (_alreadyHitEnemies.Contains(other.gameObject)) return;
            _alreadyHitEnemies.Add(other.gameObject);

            // 타격 성공 시 PlayerManager의 마나 15 증가
            if (PlayerManager.instance != null)
            {
                PlayerManager.instance.Mana += 15f;
            }

            Debug.Log("타격 성공");
        }
    }
}