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

    public float maxStunGauge = 34f;  // ✔ 최대 스턴 게이지 수정
    public float curStunGauge = 0f;
    public float stunDuration = 3f;

    private bool isUsingSkill = false;
    private bool isStunned = false;
    private bool isDead = false;

    private Animator anim;
    private BossMove move;

    void Start()
    {
        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player").transform;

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

        if (isUsingSkill)
        {
            move.StopMoving();
            return;
        }

        move.StartMoving();

        // -------------------------
        // 우선순위 : Grab > Shockwave > Rock
        // -------------------------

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

    // -------------------------
    // 스킬 함수들
    // -------------------------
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

    // -------------------------
    // 체력 / 스턴 시스템
    // -------------------------
    public void TakeDamage(float dmg)
    {
        if (isDead || isStunned) return;

        curHp -= dmg;

        if (curHp <= 0)
        {
            Die();
        }
    }

    public void TakeStun(float amount)
    {
        if (isDead || isStunned) return;

        curStunGauge += amount;

        // ✔ 스턴 조건: 스턴 게이지가 정확히 최대치와 같을 때만
        if (curStunGauge == maxStunGauge)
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

    // ✔ 애니메이션 이벤트에서 스턴 종료
    public void AE_StunEnd()
    {
        isStunned = false;
        curStunGauge = 0f;   // 스턴 게이지 초기화
        move.StartMoving();
    }

    // -------------------------
    // Death
    // -------------------------
    void Die()
    {
        isDead = true;
        isUsingSkill = false;
        isStunned = false;

        move.StopMoving();
        anim.SetTrigger("Death");
    }

    public void AE_DeathEnd()
    {
        Destroy(gameObject);
    }
}