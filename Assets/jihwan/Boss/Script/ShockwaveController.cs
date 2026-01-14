using UnityEngine;

public class ShockwaveController : MonoBehaviour
{
    [Header("Shockwave Settings")]
    public float growSpeed = 5f;
    public float maxScale = 6f;
    public float duration = 1.5f;

    private float timer = 0f;
    private float originalZ;

    void Start()
    {
        originalZ = transform.localScale.z;
        transform.localScale = new Vector3(0f, 0f, originalZ);
    }

    void Update()
    {
        timer += Time.deltaTime;

        // Shockwave 크기 확장
        transform.localScale = Vector3.Lerp(
            transform.localScale,
            new Vector3(maxScale, maxScale, originalZ),
            Time.deltaTime * growSpeed
        );

        if (timer >= duration)
        {
            gameObject.SetActive(false);
            timer = 0f;
            transform.localScale = new Vector3(0f, 0f, originalZ);
        }
    }
}