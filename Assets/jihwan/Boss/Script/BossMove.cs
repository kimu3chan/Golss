using UnityEngine;

public class BossMove : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float rotateSpeed = 8f;

    public bool canMove = true;
    private bool stepDelay = false;

    private Transform player;
    private Animator anim;

    [Header("Step Effect")]
    public GameObject leftFootDustPrefab;
    public GameObject rightFootDustPrefab;
    public Transform leftFootPos;
    public Transform rightFootPos;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        anim = GetComponentInChildren<Animator>();

        // 🔥 플레이어와 보스의 충돌 무시 → 튀어오르는 문제 해결
        Collider bossCol = GetComponent<Collider>();
        Collider playerCol = player.GetComponent<Collider>();

        if (bossCol != null && playerCol != null)
        {
            Physics.IgnoreCollision(bossCol, playerCol, true);
        }
    }

    void Update()
    {
        if (player == null || anim == null) return;

        if (!canMove || stepDelay)
        {
            anim.SetBool("IsMoving", false);
            return;
        }

        Vector3 dir = player.position - transform.position;
        dir.y = 0;

        if (dir.sqrMagnitude > 0.05f)
        {
            Quaternion targetRot = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRot,
                rotateSpeed * Time.deltaTime
            );

            transform.position += transform.forward * moveSpeed * Time.deltaTime;
            anim.SetBool("IsMoving", true);
        }
        else
        {
            anim.SetBool("IsMoving", false);
        }
    }

    // ===================== 애니메이션 이벤트 =====================

    public void AE_StepLeft()
    {
        SpawnStepDustLeft();
        StartCoroutine(StepImpact());
        anim.SetTrigger("StepRight");
    }

    public void AE_StepRight()
    {
        SpawnStepDustRight();
        StartCoroutine(StepImpact());
        anim.SetTrigger("StepLeft");
    }

    // ============================================================

    private System.Collections.IEnumerator StepImpact()
    {
        stepDelay = true;

        transform.position += transform.forward * 0.15f;
        

        yield return new WaitForSeconds(0.1f);

        stepDelay = false;
    }

    private void SpawnStepDustLeft()
    {
        if (leftFootDustPrefab == null || leftFootPos == null) return;

        GameObject dust = Instantiate(leftFootDustPrefab, leftFootPos.position, Quaternion.identity);
        Destroy(dust, 2f);
    }

    private void SpawnStepDustRight()
    {
        if (rightFootDustPrefab == null || rightFootPos == null) return;

        GameObject dust = Instantiate(rightFootDustPrefab, rightFootPos.position, Quaternion.identity);
        Destroy(dust, 2f);
    }

    // =====================================================

    public void StopMoving()
    {
        canMove = false;
        anim.SetBool("IsMoving", false);
    }

    public void StartMoving()
    {
        canMove = true;
    }
}
