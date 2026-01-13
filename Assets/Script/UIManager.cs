using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public GameObject startPanel;

    public GameObject optionPanel_Sound;
    public GameObject optionPanel_Key;
    public GameObject optionPanel_Setting;
    public GameObject warningPanel;
    public GameObject RecordPanel;
    public GameObject TutorialPanel;

    private bool waitingForEscConfirm = false; // ESC 2단계용 플래그

    /* ================= Start 버튼 ================= */
    public void OnClickStartButton()
    {
        if (KeyRebindUIManager.Instance.HasNoneBinding())
        {
            warningPanel.SetActive(true);
        }
        else
            SceneManager.LoadScene("Play");
    }

    /* ================= Option 열기 ================= */
    public void OpenOption()
    {
        OpenSoundPanel();
    }

    public void OpenSoundPanel()
    {
        optionPanel_Sound.SetActive(true);
        optionPanel_Key.SetActive(false);
        optionPanel_Setting.SetActive(false);
    }

    public void OpenKeyPanel()
    {
        optionPanel_Key.SetActive(true);
        optionPanel_Sound.SetActive(false);
        optionPanel_Setting.SetActive(false);
    }

    public void OpenSettingPanel()
    {
        optionPanel_Setting.SetActive(true);
        optionPanel_Sound.SetActive(false);
        optionPanel_Key.SetActive(false);
    }

    public void LeaveGame()
    {
        EditorApplication.isPlaying = false;
        Application.Quit();
    }

    /* ================= X 버튼 ================= */
    public void OnClickClosePanel(GameObject panel)
    {
        // Key 패널 + None 상태면 경고창
        if ((panel == optionPanel_Key || panel == optionPanel_Sound || panel == optionPanel_Setting) &&
            KeyRebindUIManager.Instance.HasNoneBinding())
        {
            WarningPopupController.Instance.Show();
            waitingForEscConfirm = true; // ESC 2단계 대기 시작
            return;
        }

        panel.SetActive(false);
        startPanel.SetActive(true);
    }

    /* ================= ESC 처리 ================= */
    void Update()
    {
        if (!Keyboard.current.escapeKey.wasPressedThisFrame)
            return;

        HandleEscape();
    }

    void HandleEscape()
    {
        // 1️⃣ 경고창이 열려 있으면 ESC로 닫기
        if (WarningPopupController.Instance.IsOpen())
        {
            WarningPopupController.Instance.Hide();
            waitingForEscConfirm = false; // ESC 2단계 초기화
            return;
        }

        // 2️⃣ Key 패널 + None 상태 → ESC 2단계 처리
        if ((optionPanel_Key.activeSelf || optionPanel_Setting.activeSelf || optionPanel_Sound.activeSelf) && KeyRebindUIManager.Instance.HasNoneBinding())
        {
            if (!waitingForEscConfirm)
            {
                WarningPopupController.Instance.Show(); // 첫 번째 ESC → 경고창
                waitingForEscConfirm = true;
                return;
            }
            else
            {
                CloseAllOptionPanels(); // 두 번째 ESC → 패널 닫기
                waitingForEscConfirm = false;
                return;
            }
        }

        // 3️⃣ 옵션 패널이 열려 있으면 그냥 닫기
        if (optionPanel_Sound.activeSelf ||
            optionPanel_Key.activeSelf ||
            optionPanel_Setting.activeSelf||
            RecordPanel.activeSelf ||
            TutorialPanel.activeSelf)
        {
            CloseAllOptionPanels();
            waitingForEscConfirm = false;
            return;
        }
    }

    void CloseAllOptionPanels()
    {
        optionPanel_Sound.SetActive(false);
        optionPanel_Key.SetActive(false);
        optionPanel_Setting.SetActive(false);
        RecordPanel.SetActive(false);
        startPanel.SetActive(true);
        TutorialPanel.SetActive(false);
    }

    public void OpenRecord()
    {
        RecordPanel.SetActive(true);
    }

    public void OpenTutorial()
    {
        TutorialPanel.SetActive(true);
    }
}
