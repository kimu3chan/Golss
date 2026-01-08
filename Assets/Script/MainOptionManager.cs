using UnityEngine;

public class MainOptionManager : MonoBehaviour
{
    public GameObject mainPanel;          // 메인 화면
    public GameObject optionPanel_Setting;
    public GameObject optionPanel_Key;
    public GameObject optionPanel_Sound;

    void Update()
    {
        
    }

    // Option 버튼 클릭 시
    public void OpenOption()
    {
        optionPanel_Setting.SetActive(true);
        optionPanel_Key.SetActive(false);
        optionPanel_Sound.SetActive(false);
    }

    void HandleEscape()
    {
        // MainPanel이 켜져 있을 때만 적용
        if (mainPanel.activeSelf)
        {
            // OptionPanel이 켜져 있는 경우
            if (optionPanel_Setting.activeSelf || optionPanel_Key.activeSelf || optionPanel_Sound.activeSelf)
            {
                // 그냥 OptionPanel만 닫기
                CloseOptionPanel();
            }
            // MainPanel만 켜져 있는 상태면 ESC 아무 것도 안 함
        }
    }

    void CloseOptionPanel()
    {
        optionPanel_Setting.SetActive(false);
        optionPanel_Key.SetActive(false);
        optionPanel_Sound.SetActive(false);
    }
}