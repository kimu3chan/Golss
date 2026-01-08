using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class Skill_Select : MonoBehaviour
{
    public GameObject skillImage;
    public RectTransform imageMovePositions;
    public float selectSpacing = 20f;
    public float loadTime = 0.5f;
    public float spascingTime = 0.5f;
    
    private float reloadSpacing = -100f;
    private HorizontalLayoutGroup horizontalLayoutGroup;
    private RectTransform skillRects;
    private Vector2 originalPositions;
    [HideInInspector]public bool onSelect = false;

    void Start()
    {
        horizontalLayoutGroup = skillImage.GetComponent<HorizontalLayoutGroup>();
        if (horizontalLayoutGroup == null)
        {
            Debug.LogError("No HorizontalLayoutGroup found");
        }
        skillRects =  skillImage.GetComponent<RectTransform>();
        if (imageMovePositions == null)
        {
            Debug.LogError("No ImageMovePositions found");
        }
        
        originalPositions = skillRects.anchoredPosition;
    }

    public void SkillSelect()
    {
        StopAllCoroutines();
        StartCoroutine(Spacing(selectSpacing, spascingTime));

        skillRects
            .DOAnchorPos(imageMovePositions.anchoredPosition, loadTime)
            .SetEase(Ease.OutCubic);

        onSelect = true;
    }

    public void SkillSelectReload()
    {
        StopAllCoroutines();
        StartCoroutine(Spacing(reloadSpacing, spascingTime));

        skillRects
            .DOAnchorPos(originalPositions, loadTime)
            .SetEase(Ease.OutCubic);

        onSelect = false;
    }


    IEnumerator Spacing(float target, float duration)
    {
        if (horizontalLayoutGroup == null)
            yield break;

        float startSpacing = horizontalLayoutGroup.spacing;
        float elapsed = 0f;

        RectTransform layoutRect =
            horizontalLayoutGroup.GetComponent<RectTransform>();

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            horizontalLayoutGroup.spacing =
                Mathf.Lerp(startSpacing, target, t);

            LayoutRebuilder.ForceRebuildLayoutImmediate(layoutRect);
            yield return null;
        }

        horizontalLayoutGroup.spacing = target;
    }
}