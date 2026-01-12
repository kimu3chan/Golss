using System;
using UnityEngine;

public class Skill_Boom : MonoBehaviour
{
    public GameObject boom;

    private bool isHit;
    
    private void OnEnable()
    {
        isHit = false;
    }
    

    private void OnTriggerEnter(Collider other)
    {
        if (isHit) return;
        if (!other.gameObject.CompareTag("Boss")) return;
        if (boom == null) return;

        isHit = true;

        // 폭발 위치
        boom.transform.position = transform.position;
        boom.SetActive(true);
        
        // 마지막에 비활성화
        gameObject.SetActive(false);
    }
}