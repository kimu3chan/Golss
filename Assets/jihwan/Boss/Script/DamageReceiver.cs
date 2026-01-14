using UnityEngine;

public class DamageReceiver : MonoBehaviour
{
    public void ApplyDamage(float damage)
    {
        PlayerManager.instance.TakeDamage(damage);
    }
}