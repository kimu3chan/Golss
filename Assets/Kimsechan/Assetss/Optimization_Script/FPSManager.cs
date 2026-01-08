using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class FPSManager : MonoBehaviour
{
    TMP_Dropdown options;
    List<string> optionList = new List<string>();

    private QualitySettings qualitySettings;
    
    [HideInInspector] public int shadowIndex = 0;
    void Start()
    {
        options = GetComponent<TMP_Dropdown>();

        options.ClearOptions();
        optionList.Add("None");
        optionList.Add("32");
        optionList.Add("64");
        optionList.Add("128");
        optionList.Add("144");
        options.AddOptions(optionList);

        options.value = shadowIndex;
        options.RefreshShownValue();

        options.onValueChanged.AddListener(OnShadowChanged);

        OnShadowChanged(shadowIndex);
    }

    void OnShadowChanged(int index)
    {
        shadowIndex = index;

        switch (index)
        {
            case 0:
                Application.targetFrameRate = -1;
                break;

            case 1:
                Application.targetFrameRate = 31;
                break;

            case 2:
                Application.targetFrameRate = 63;
                break;

            case 3:
                Application.targetFrameRate = 127;
                break;
            case 4:
                Application.targetFrameRate = 143;
                break;
        }
    }
}
