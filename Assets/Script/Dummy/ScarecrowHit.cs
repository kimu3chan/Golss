using UnityEngine;

public class ScarecrowHit : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Boss"))
            return;

        DummyTarget dummy = other.GetComponent<DummyTarget>();
        if (dummy == null)
            return;

        // ✅ 카메라 기준 넉백
        dummy.OnHit();
    }
}