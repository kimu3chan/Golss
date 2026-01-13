using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class ShadowManager : MonoBehaviour
{
    TMP_Dropdown options;
    List<string> optionList = new List<string>();

    private QualitySettings qualitySettings;
    
    [HideInInspector] public int shadowIndex = 0;
    void Start()
    {
        options = GetComponent<TMP_Dropdown>();

        options.ClearOptions();
        optionList.Add("High");
        optionList.Add("Medium");
        optionList.Add("Low");
        optionList.Add("None");
        options.AddOptions(optionList);

        options.value = shadowIndex + 1;
        options.RefreshShownValue();

        options.onValueChanged.AddListener(OnShadowChanged);

        OnShadowChanged(shadowIndex);
    }

    void OnShadowChanged(int index)
    {
        shadowIndex = index;

        switch (index)
        {
            case 0: // High
                QualitySettings.SetQualityLevel(3);
                break;

            case 1: // Medium
                QualitySettings.SetQualityLevel(2);
                break;

            case 2: // Low
                QualitySettings.SetQualityLevel(1);
                break;

            case 3: // None
                QualitySettings.SetQualityLevel(0);
                break;
        }
    }

}
