using UnityEngine;

public class BossMove : MonoBehaviour
{
    public float stepDistance = 0.6f;
    public bool canMove = true;

    private Transform player;
    private Animator anim;
    private Rigidbody rb;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();

        // 시작할 때 플레이어 방향 바라보기
        if (player != null)
        {
            Vector3 dir = player.position - transform.position;
            dir.y = 0; // 수직 회전 제거
            if (dir != Vector3.zero)
            {
                transform.rotation = Quaternion.LookRotation(dir);
            }
        }
    }

    void Update()
    {
        if (!canMove || player == null)
        {
            anim.SetBool("IsMoving", false);
            return;
        }

        Vector3 dir = player.position - transform.position;
        dir.y = 0;

        if (dir != Vector3.zero)
        {
            Quaternion targetRot = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, 8f * Time.deltaTime);
        }

        anim.SetBool("IsMoving", true);
    }

    public void AE_StepLeft()
    {
        if (!canMove) return;

        rb.MovePosition(rb.position + transform.forward * stepDistance);
        anim.SetTrigger("StepRight");
    }

    public void AE_StepRight()
    {
        if (!canMove) return;

        rb.MovePosition(rb.position + transform.forward * stepDistance);
        anim.SetTrigger("StepLeft");
    }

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