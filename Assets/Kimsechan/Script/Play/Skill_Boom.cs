using Unity.VisualScripting;
using UnityEngine;

public class Skill_Boom : MonoBehaviour
{
    public GameObject boom;
    private bool isHit = false;

    private void OnCollisionEnter(Collision collision)
    {
        if (isHit) return;
        if (!collision.gameObject.CompareTag("Boss")) return;
        if (boom == null) return;

        isHit = true;

        boom.transform.position = transform.position;
        boom.SetActive(true);

        gameObject.SetActive(false);
    }
}
