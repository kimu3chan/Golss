using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class HitGolbalVolume : MonoBehaviour
{
    public Volume volume;

    private Vignette vignette;
    private Color originalVignetteColor;
    private float originalIntensity;

    [SerializeField] private float hitIntensity = 0.222f;
    [SerializeField] private float hitDuration = 0.1f;
    [SerializeField] private float resetDelay = 0.3f;

    private Coroutine hitRoutine;

    private void Start()
    {
        if (volume == null)
        {
            Debug.LogError("HitGolbalVolume : Volume이 할당되지 않음");
            return;
        }

        if (volume.profile == null)
        {
            Debug.LogError("HitGolbalVolume : Volume Profile이 없음");
            return;
        }

        if (!volume.profile.TryGet(out vignette))
        {
            Debug.LogError("HitGolbalVolume : Vignette가 Profile에 없음");
            return;
        }

        originalVignetteColor = vignette.color.value;
        originalIntensity = vignette.intensity.value;
    }


    public void OnHitGolbalVolume()
    {
        if (hitRoutine != null)
            StopCoroutine(hitRoutine);

        hitRoutine = StartCoroutine(VignetteHitEffect());
    }

    IEnumerator VignetteHitEffect()
    {
        Debug.Log("VignetteHitEffect()");
        vignette.color.value = Color.red;
        vignette.intensity.value = hitIntensity;

        yield return new WaitForSeconds(hitDuration);

        float elapsed = 0f;
        while (elapsed < resetDelay)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / resetDelay;

            vignette.color.value = Color.Lerp(Color.red, originalVignetteColor, t);
            vignette.intensity.value = Mathf.Lerp(hitIntensity, originalIntensity, t);

            yield return null;
        }

        vignette.color.value = originalVignetteColor;
        vignette.intensity.value = originalIntensity;

        hitRoutine = null;
    }
}