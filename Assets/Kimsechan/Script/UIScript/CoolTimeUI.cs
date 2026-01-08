using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CoolTimeUI : MonoBehaviour
{
    private Image coolImage;
    private Coroutine coolRoutine;

    void Awake()
    {
        coolImage = GetComponent<Image>();
        coolImage.fillAmount = 1f; // 기본은 쿨타임 없음
    }

    public void StartCoolTime(float duration)
    {
        if (coolRoutine != null)
            StopCoroutine(coolRoutine);

        coolRoutine = StartCoroutine(CoolTimeRoutine(duration));
    }

    IEnumerator CoolTimeRoutine(float duration)
    {
        float time = 0f;
        coolImage.fillAmount = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            coolImage.fillAmount = time / duration;
            yield return null;
        }

        coolImage.fillAmount = 1f;
        coolRoutine = null;
    }
}