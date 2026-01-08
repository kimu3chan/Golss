using UnityEngine;
using UnityEngine.UI;

public class SettingPanelBrightness : MonoBehaviour
{
    public Slider brightnessSlider;
    public Image brightnessOverlay;
    private float minDarkness = 0.5f;

    void Start()
    {
        // 저장된 밝기 불러오기, 없으면 100
        float savedBrightness = PlayerPrefs.GetFloat("Brightness", 100f);
        brightnessSlider.minValue = 0;
        brightnessSlider.maxValue = 100;
        brightnessSlider.value = savedBrightness;

        UpdateBrightness(savedBrightness);

        brightnessSlider.onValueChanged.AddListener(value =>
        {
            UpdateBrightness(value);
            // 값 저장
            PlayerPrefs.SetFloat("Brightness", value);
        });
    }

    public void UpdateBrightness(float value)
    {
        float alpha = minDarkness * (1f - (value / 100f));
        brightnessOverlay.color = new Color(0f, 0f, 0f, alpha);
    }
}