using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class FPSManager : MonoBehaviour
{
    TMP_Dropdown options;
    List<string> optionList = new List<string>();

    void OnEnable()
    {
        if (options == null)
            options = GetComponent<TMP_Dropdown>();

        options.ClearOptions();
        optionList = new List<string> { "None", "32", "64", "128", "144" };
        options.AddOptions(optionList);

        // ⚡ SettingData 값으로 초기화
        options.value = SettingData.Instance.fpsIndex;
        options.RefreshShownValue();

        options.onValueChanged.RemoveAllListeners();
        options.onValueChanged.AddListener(OnFPSChanged);
    }

    void OnFPSChanged(int index)
    {
        // ⚡ FPS만 SettingData에 저장
        SettingData.Instance.fpsIndex = index;

        switch (index)
        {
            case 0: Application.targetFrameRate = -1; break;
            case 1: Application.targetFrameRate = 31; break;
            case 2: Application.targetFrameRate = 63; break;
            case 3: Application.targetFrameRate = 127; break;
            case 4: Application.targetFrameRate = 143; break;
        }
    }
}