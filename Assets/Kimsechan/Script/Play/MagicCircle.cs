using UnityEngine;

public class MagicCircle : MonoBehaviour
{
    private GameObject target;
    private void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");

        if (player == null)
        {
            Debug.LogError("Player not found");
            return;
        }
        target = player.gameObject;
    }

    private void Update()
    {
        transform.position = target.transform.position + new Vector3(0, 0.05f, 0);
    }
}
