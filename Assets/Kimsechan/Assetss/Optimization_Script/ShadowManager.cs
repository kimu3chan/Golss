using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ShadowManager : MonoBehaviour
{
    TMP_Dropdown options;
    List<string> optionList = new List<string>();

    void OnEnable()
    {
        if (options == null)
            options = GetComponent<TMP_Dropdown>();

        options.ClearOptions();
        optionList = new List<string> { "High", "Medium", "Low", "None" };
        options.AddOptions(optionList);

        // ⚡ SettingData 값으로 초기화
        options.value = SettingData.Instance.shadowIndex;
        options.RefreshShownValue();

        options.onValueChanged.RemoveAllListeners();
        options.onValueChanged.AddListener(OnShadowChanged);
    }

    void OnShadowChanged(int index)
    {
        // ⚡ Shadow만 SettingData에 저장
        SettingData.Instance.shadowIndex = index;

        switch (index)
        {
            case 0: QualitySettings.SetQualityLevel(3); break;
            case 1: QualitySettings.SetQualityLevel(2); break;
            case 2: QualitySettings.SetQualityLevel(1); break;
            case 3: QualitySettings.SetQualityLevel(0); break;
        }
    }
}