using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class YOU_DIEAnimation : MonoBehaviour
{
    [Header("UI Elements")]
    public Image[] images;          // 4개
    public float[] targetAlphas;    // 이미지별 최대 알파 (0~255)
    public TextMeshProUGUI text;

    [Header("Animation Settings")]
    public float scaleDuration = 0.8f;   // 스케일 시간
    public float fadeDuration = 2.0f;    // 페이드 시간
    public float startScale = 0.6f;
    public float endScale = 1.0f;

    [Header("Text Spacing")]
    public float targetCharacterSpacing = -14f;

    private Sequence seq;

    private void OnEnable()
    {
        PlayAnimation();
    }

    private void OnDisable()
    {
        seq?.Kill();
    }

    void PlayAnimation()
    {
        seq?.Kill();
        seq = DOTween.Sequence();

        // 초기 상태
        transform.localScale = Vector3.one * startScale;

        for (int i = 0; i < images.Length; i++)
        {
            if (images[i] == null) continue;
            var c = images[i].color;
            c.a = 0f;
            images[i].color = c;
        }

        if (text != null)
        {
            var c = text.color;
            c.a = 0f;
            text.color = c;
        }

        transform.DOScale(endScale, scaleDuration)
            .SetEase(Ease.OutCirc);

        // 🔹 이미지 페이드 (느리게)
        for (int i = 0; i < images.Length; i++)
        {
            if (images[i] == null) continue;
            if (i >= targetAlphas.Length) continue;

            float alpha = targetAlphas[i] / 255f;

            images[i].DOFade(alpha, fadeDuration)
                .SetEase(Ease.InExpo);
        }

        // 🔹 텍스트 페이드 + 자간
        if (text != null)
        {
            float startSpacing = text.characterSpacing; // 현재 값

            text.DOFade(1f, fadeDuration)
                .SetEase(Ease.InExpo);

            DOTween.To(
                () => startSpacing,
                x =>
                {
                    startSpacing = x;
                    text.characterSpacing = x;
                },
                targetCharacterSpacing,
                fadeDuration
            ).SetEase(Ease.InQuart);
        }
    }
}
