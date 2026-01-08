using UnityEngine;
using UnityEngine.UI;

public class DeathButtonHover : MonoBehaviour
{
    public Image backgroundImage; // 버튼 원형 배경
    public Color hoverColor = new Color(0f, 1f, 0f, 0.3f); // 초록빛, alpha 0.3
    private Color normalColor;

    private Button button;

    void Start()
    {
        button = GetComponent<Button>();
        normalColor = backgroundImage.color;
    }

    public void OnPointerEnter()
    {
        backgroundImage.color = hoverColor;
    }

    public void OnPointerExit()
    {
        backgroundImage.color = normalColor;
    }
}