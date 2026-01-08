using UnityEngine;

public class BossAI : MonoBehaviour
{
    public Transform player;

    public float rockRange = 10f;
    public float grabRange = 2f;
    public float shockwaveRange = 5f;
    
    public float rockCooldown = 4f;
    public float grabCooldown = 3f;
    public float shockwaveCooldown = 5f;

    private float rockTimer = 0f;
    private float grabTimer = 0f;
    private float shockwaveTimer = 0f;

    private bool isUsingSkill = false;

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
        if (player == null) return;

        rockTimer -= Time.deltaTime;
        grabTimer -= Time.deltaTime;
        shockwaveTimer -= Time.deltaTime;

        float dist = Vector3.Distance(transform.position, player.position);

        if (isUsingSkill)
        {
            move.StopMoving();
            return;
        }

        move.StartMoving();

        // -------------------------
        // 스킬 우선순위 + 범위 겹침 제거
        // -------------------------

        // 1) Grab
        if (grabTimer <= 0f && dist <= grabRange)
        {
            UseGrab();
            return;
        }

        // 2) Shockwave (Grab 범위 제외)
        if (shockwaveTimer <= 0f && dist > grabRange && dist <= shockwaveRange)
        {
            UseShockwave();
            return;
        }

        // 3) Rock (Grab+Shockwave 범위 제외)
        if (rockTimer <= 0f && dist > shockwaveRange && dist <= rockRange)
        {
            UseRock();
            return;
        }
    }



    // -------------------------
    // Grab Bool 방식
    // -------------------------
    void UseGrab()
    {
        isUsingSkill = true;
        grabTimer = grabCooldown;

        move.StopMoving();

        anim.SetBool("GrabSkill", true); // Bool ON

        Debug.Log("GrabSkill = TRUE");
    }
    
    void UseShockwave()
    {
        isUsingSkill = true;
        shockwaveTimer = shockwaveCooldown;

        move.StopMoving();

        anim.SetBool("ShockWaveSkill", true); // Bool ON
        
        Debug.Log("ShockwaveSkill = TRUE");
    }

    // -------------------------
    // Rock Bool 방식
    // -------------------------
    void UseRock()
    {
        isUsingSkill = true;
        rockTimer = rockCooldown;

        move.StopMoving();

        anim.SetBool("RockSkill", true); // Bool ON

        Debug.Log("RockSkill = TRUE");
    }

    // 애니메이션 이벤트에서 호출
    public void AE_SkillFinished()
    {
        isUsingSkill = false;

        anim.SetBool("GrabSkill", false);
        anim.SetBool("RockSkill", false);
        anim.SetBool("ShockWaveSkill", false); // 추가

        move.StartMoving();

        Debug.Log("Skill finished → All bools OFF");
    }
}
