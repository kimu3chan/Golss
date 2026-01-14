// ======================= BossMove.cs =======================
using UnityEngine;

public class BossMove : MonoBehaviour
{
    public float stepDistance = 0.6f;
    public bool canMove = true;

    private Transform player;
    private Animator anim;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;
        else
            Debug.LogError("Player 태그 오브젝트를 찾을 수 없음");

        anim = GetComponentInChildren<Animator>();
        if (anim == null)
            Debug.LogError("Boss 또는 자식에 Animator 컴포넌트가 없음");

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        CapsuleCollider col = GetComponent<CapsuleCollider>();
        if (col == null)
        {
            col = gameObject.AddComponent<CapsuleCollider>();
            col.isTrigger = true;
            col.height = 3f;
            col.center = new Vector3(0, 1.5f, 0);
            col.radius = 1f;
        }
    }


    void Update()
    {
        if (player == null || anim == null)
            return;

        if (!canMove)
        {
            anim.SetBool("IsMoving", false);
            return;
        }

        Vector3 dir = player.position - transform.position;
        dir.y = 0;

        if (dir != Vector3.zero)
        {
            Quaternion rot = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                rot,
                8f * Time.deltaTime
            );
        }

        anim.SetBool("IsMoving", true);
    }


    public void AE_StepLeft()
    {
        if (!canMove || anim == null) return;

        transform.position += transform.forward * stepDistance;
        anim.SetTrigger("StepRight");
    }


    public void AE_StepRight()
    {
        if (!canMove) return;
        transform.position += transform.forward * stepDistance;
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