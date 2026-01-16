// ======================= BossAI.cs =======================
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class BossAI : MonoBehaviour
{
    public Transform player;

    [Header("Skill Ranges")]
    public float rockRange = 10f;
    public float grabRange = 2f;
    public float shockwaveRange = 5f;

    [Header("Cooldowns")]
    public float rockCooldown = 4f;
    public float grabCooldown = 3f;
    public float shockwaveCooldown = 5f;

    private float rockTimer = 0f;
    private float grabTimer = 0f;
    private float shockwaveTimer = 0f;

    [Header("HP / Stun")]
    public float maxHp = 100f;
    public float curHp = 100f;

    public float Hp
    {
        get { return curHp; }
        set
        {
            curHp = Mathf.Clamp(value, 0, maxHp);

            if (_bossbar != null)
                _bossbar.DecreaseHp(curHp, maxHp);
        }
    }


    public float maxStunGauge = 34f;
    public float curStunGauge = 0f;
    public float stunDuration = 3f;
    
    private Bossbar  _bossbar;

    private bool isUsingSkill = false;
    private bool isStunned = false;
    private bool isDead = false;

    public bool canUseSkill = true;

    public Animator anim;
    private BossMove move;

    void Start()
    {
        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player").transform;
        
        GameObject hpObj = GameObject.FindGameObjectWithTag("BossHp");
        if (hpObj != null)
        {
            _bossbar = hpObj.GetComponent<Bossbar>();
        }
        else
        {
            Debug.LogWarning("BossHp 태그 오브젝트를 찾을 수 없습니다.");
        }


        curHp =  maxHp;
        anim = GetComponent<Animator>();
        move = GetComponent<BossMove>();
    }

    void Update()
    {
        if (isDead) return;

        rockTimer -= Time.deltaTime;
        grabTimer -= Time.deltaTime;
        shockwaveTimer -= Time.deltaTime;

        if (isStunned)
        {
            move.StopMoving();
            return;
        }

        if (player == null) return;

        float dist = Vector3.Distance(transform.position, player.position);

        // 보스 이동은 BossMove에서만
        if (isUsingSkill)
        {
            move.StopMoving();
            return;
        }

        move.StartMoving();

        // 스킬 우선순위
        if (grabTimer <= 0f && dist <= grabRange)
        {
            UseGrab();
            return;
        }

        if (shockwaveTimer <= 0f && dist > grabRange && dist <= shockwaveRange)
        {
            UseShockwave();
            return;
        }

        if (rockTimer <= 0f && dist > shockwaveRange && dist <= rockRange)
        {
            UseRock();
            return;
        }
    }

    void UseGrab()
    {
        isUsingSkill = true;
        grabTimer = grabCooldown;
        move.StopMoving();
        anim.SetBool("GrabSkill", true);
    }

    void UseShockwave()
    {
        isUsingSkill = true;
        shockwaveTimer = shockwaveCooldown;
        move.StopMoving();
        anim.SetBool("ShockWaveSkill", true);
    }

    void UseRock()
    {
        isUsingSkill = true;
        rockTimer = rockCooldown;
        move.StopMoving();
        anim.SetBool("RockSkill", true);
    }

    public void AE_SkillFinished()
    {
        isUsingSkill = false;
        anim.SetBool("GrabSkill", false);
        anim.SetBool("RockSkill", false);
        anim.SetBool("ShockWaveSkill", false);

        move.StartMoving();
    }

    // ===== Damage / Stun =====
    public void TakeDamage(float dmg)
    {
        if (isDead || isStunned) return;

        Hp -= dmg;
        if (curHp <= 0)
        {
            Die();
            return;
        }

        curStunGauge += dmg;
        if (curStunGauge >= maxStunGauge)
        {
            StartStun();
        }
    }

    void StartStun()
    {
        isStunned = true;
        isUsingSkill = false;
        anim.SetBool("GrabSkill", false);
        anim.SetBool("RockSkill", false);
        anim.SetBool("ShockWaveSkill", false);
        move.StopMoving();
        anim.SetTrigger("Stun");
        curStunGauge = maxStunGauge;
        Invoke("StartAwake", stunDuration);
    }

    void StartAwake()
    {
        anim.SetTrigger("StunEnd");
    }

    public void AE_StunEnd()
    {
        isStunned = false;
        curStunGauge = 0f;
        move.StartMoving();
    }

    void Die()
    {
        isDead = true;
        isUsingSkill = false;
        isStunned = false;
        move.StopMoving();
        anim.SetTrigger("Death");
        anim.SetBool("Dead", true);
    }

    public void AE_DeathEnd()
    {
        Destroy(gameObject);
    }
}
