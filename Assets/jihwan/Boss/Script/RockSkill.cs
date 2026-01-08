using UnityEngine;

public class RockSkill : MonoBehaviour
{
    public GameObject rockPrefab;
    public Transform throwHand;
    private Transform player;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    // 애니메이션 이벤트에서 실행
    public void AE_ShootRock()
    {
        if (rockPrefab == null || throwHand == null) return;

        GameObject rock = Instantiate(rockPrefab, throwHand.position, throwHand.rotation);
        Rigidbody rb = rock.GetComponent<Rigidbody>();

        Vector3 dir = (player.position - throwHand.position).normalized;
        rb.AddForce(dir * 20f, ForceMode.Impulse);
    }

    public void AE_EndRock()
    {
        GetComponentInParent<BossAI>().AE_SkillFinished();
    }
}