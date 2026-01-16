using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class Bossbar : MonoBehaviour
{
    private Image barImage;             
    public Image backgroundhpbarImage;  

    // 앞쪽과 뒤쪽 트윈을 각각 따로 저장하여 안전하게 관리합니다.
    private Tween frontTween;           
    private Tween backTween;            

    void Awake() // Start보다 Awake에서 초기화하는 것이 안전합니다.
    {
        barImage = GetComponent<Image>();
    }

    public void DecreaseHp(float hp, float maxhp)
    {
        if (maxhp <= 0) return; // 0으로 나누기 방지

        float targetFill = hp / maxhp;

        // 1. 앞쪽 바 애니메이션 제어
        if (frontTween != null && frontTween.IsActive()) frontTween.Kill();

        frontTween = DOTween.To(
            () => barImage.fillAmount, 
            x => barImage.fillAmount = x, 
            targetFill, 
            0.4f
        ).SetEase(Ease.OutBack);

        // 2. 뒤쪽 배경 바 애니메이션 제어 (따로 관리하여 꼬임 방지)
        if (backTween != null && backTween.IsActive()) backTween.Kill();

        backTween = DOTween.To(
            () => backgroundhpbarImage.fillAmount, 
            x => backgroundhpbarImage.fillAmount = x, 
            targetFill, 
            0.8f
        ).SetEase(Ease.OutCubic);
    }
}
