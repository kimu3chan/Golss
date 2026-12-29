#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject startPanel;
    public GameObject optionPanel_Sound;
    public GameObject optionPanel_Key;
    public GameObject optionPanel_Setting;
    public GameObject warningPanel;
    public GameObject TutorialPanel;

    private bool waitingForEscConfirm = false;

    void Update()
    {
        if (!Keyboard.current.escapeKey.wasPressedThisFrame) return;
        HandleEscape();
    }

    void HandleEscape()
    {
        if (WarningPopupController.Instance.IsOpen())
        {
            WarningPopupController.Instance.Hide();
            waitingForEscConfirm = false;
            return;
        }

        if ((optionPanel_Key.activeSelf || optionPanel_Setting.activeSelf || optionPanel_Sound.activeSelf)
            && KeyRebindUIManager.Instance.HasNoneBinding())
        {
            if (!waitingForEscConfirm)
            {
                WarningPopupController.Instance.Show();
                waitingForEscConfirm = true;
                return;
            }
            else
            {
                CloseAllOptionPanels();
                waitingForEscConfirm = false;
                return;
            }
        }

        if (optionPanel_Sound.activeSelf || optionPanel_Key.activeSelf || optionPanel_Setting.activeSelf || TutorialPanel.activeSelf)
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
        TutorialPanel.SetActive(false);
        startPanel.SetActive(true);
    }

    public void OnClickStartButton()
    {
        if (KeyRebindUIManager.Instance.HasNoneBinding())
        {
            warningPanel.SetActive(true);
        }
        else
        {
            SceneManager.LoadScene("Play");
        }
    }

    public void OpenTutorial() => SceneManager.LoadScene("Tutorial");

    public void OpenOption() => OpenSoundPanel();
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
        // ⚡ FPS/Shadow OnEnable에서 초기화
    }

    public void LeaveGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
    Application.Quit();
#endif
    }


    public void OnClickClosePanel(GameObject panel)
    {
        if ((panel == optionPanel_Key || panel == optionPanel_Sound || panel == optionPanel_Setting)
            && KeyRebindUIManager.Instance.HasNoneBinding())
        {
            WarningPopupController.Instance.Show();
            waitingForEscConfirm = true;
            return;
        }
        panel.SetActive(false);
        startPanel.SetActive(true);
    }
}
