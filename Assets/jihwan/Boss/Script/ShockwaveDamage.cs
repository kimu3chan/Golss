using UnityEngine;

public class ShockwaveDamage : MonoBehaviour
{
    public float damage = 10;
    private bool hasHit;

    private void OnTriggerEnter(Collider other)
    {
        if (hasHit) return;
        if (!other.CompareTag("Player")) return;
        if (PlayerManager.instance == null) return;

        hasHit = true;
        PlayerManager.instance.TakeDamage(damage);
    }

    private void OnEnable()
    {
        hasHit = false;
    }
}