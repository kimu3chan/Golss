using UnityEngine;

public class RockSkill : MonoBehaviour
{
    public GameObject rockPrefab;
    public Transform throwHand;
    private Transform player;

    void Start()
    {
        Debug.Log("[DEBUG] RockSkill.Start()");
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    public void AE_ShootRock()
    {
        Debug.Log("[DEBUG] AE_ShootRock() 호출됨");

        if (rockPrefab == null || throwHand == null)
        {
            Debug.LogError("[DEBUG] rockPrefab 또는 throwHand 없음!");
            return;
        }

        GameObject rock = Instantiate(rockPrefab, throwHand.position, throwHand.rotation);

        Rigidbody rb = rock.GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("[DEBUG] rockPrefab에 Rigidbody 없음!");
            return;
        }

        // 방향 계산
        Vector3 dir = (player.position - throwHand.position).normalized;
        dir.y = 0; // 돌이 위로 날아가는 것 방지

        rb.AddForce(dir * 20f, ForceMode.Impulse);

        Debug.Log("[DEBUG] rock 방향: " + dir);
    }

    public void AE_EndRock()
    {
        Debug.Log("[DEBUG] AE_EndRock() 호출됨");
        GetComponentInParent<BossAI>().AE_SkillFinished();
    }
}