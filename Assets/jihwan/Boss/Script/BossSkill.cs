using UnityEngine;

public class BossSkill : MonoBehaviour
{
    protected Animator anim;
    protected Rigidbody rb;
    protected BossMove bossMove;
    protected Transform player;

    protected virtual void Awake()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
        bossMove = GetComponent<BossMove>();

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }
}