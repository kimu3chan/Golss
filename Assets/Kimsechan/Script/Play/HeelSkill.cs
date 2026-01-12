using System.Collections;
using UnityEngine;

public class HeelSkill : MonoBehaviour
{
    public float healAmount = 7f;
    
    public void UseHeal()
    {
        PlayerManager.instance.Hp += healAmount;
    }
    
    private void OnEnable()
    {
        UseHeal();
    }
    
    private void OnParticleSystemStopped()
    {
        gameObject.SetActive(false);
    }
}