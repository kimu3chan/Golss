using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Boss : MonoBehaviour
{
    [Header("Health")]
    public float maxHealth = 100f;
    private float currentHealth;
    
    [Header("Stun")]
    public float maxStunGauge = 100f;
    public float stunGauge = 100f;
    public float stunTimer = 4f;
    
    [Header("UI")]
    public Image healthBarImage;
    
    private bool isStunned = false;
    private bool isDead = false;
    
    private Animator bossAnimator;
    
    public float CurrentHealth
    {
        get => currentHealth;
        private set
        {
            currentHealth = Mathf.Clamp(value, 0f, maxHealth);
            UpdateHealthUI();

            if (currentHealth <= 0f && !isDead)
            {
                Die();
            }
        }
    }
    
    void Start()
    {
        bossAnimator = GetComponent<Animator>();
        CurrentHealth = maxHealth;
        stunGauge = maxStunGauge;
    }
    
    public void TakeDamage(float damage)
    {
        if (isDead) return;

        CurrentHealth -= damage;

        if (!isStunned)
        {
            stunGauge -= damage;
            stunGauge = Mathf.Clamp(stunGauge, 0f, maxStunGauge);

            if (stunGauge <= 0f)
            {
                StartCoroutine(Stun());
            }
        }
    }
    
    IEnumerator Stun()
    {
        isStunned = true;
        stunGauge = 0f;
        
        bossAnimator?.SetTrigger("Stun");
        
        yield return new WaitForSeconds(stunTimer);
        
        WakeUp();
    }

    void WakeUp()
    {
        isStunned = false;
        stunGauge = maxStunGauge;
        bossAnimator?.SetTrigger("Wake");
    }
    
    void Die()
    {
        isDead = true;
        bossAnimator?.SetTrigger("Die");
    }
    
    void UpdateHealthUI()
    {
        if (healthBarImage != null)
        {
            healthBarImage.fillAmount = currentHealth / maxHealth;
        }
    }
}
