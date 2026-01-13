using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameUIManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject pausePanel;
    public GameObject optionPanel_Sound;
    public GameObject optionPanel_Key;
    public GameObject optionPanel_Setting;
    public GameObject ReplayButton;
    public GameObject LeavePausePanel;
    public GameObject HomePausePanel;

    private bool isPaused;
    private bool waitingForEscConfirm = false; // ESC 2단계 플래그

    void Update()
    {
        if (!Keyboard.current.escapeKey.wasPressedThisFrame)
            return;

        HandleEscape();
    }

    void HandleEscape()
    {
        // 1️⃣ 경고창이 열려 있으면 ESC → 닫기
        if (WarningPopupController.Instance.IsOpen())
        {
            WarningPopupController.Instance.Hide();
            waitingForEscConfirm = false;
            return;
        }

        // 2️⃣ Key 패널 + None 상태 → ESC 2단계
        if ((optionPanel_Key.activeSelf || optionPanel_Setting || optionPanel_Sound) && KeyRebindUIManager.Instance.HasNoneBinding())
        {
            if (!waitingForEscConfirm)
            {
                WarningPopupController.Instance.Show(); // 첫 번째 ESC
                waitingForEscConfirm = true;
                return;
            }
            else
            {
                CloseAllOptionPanels(); // 두 번째 ESC → 옵션 패널 닫기
                waitingForEscConfirm = false;
                pausePanel.SetActive(true); // 다시 일시정지 패널 켜기
                isPaused = true;
                return;
            }
        }

        // 3️⃣ 옵션 패널 열려 있으면 그냥 닫기
        if (optionPanel_Sound.activeSelf || optionPanel_Key.activeSelf || optionPanel_Setting.activeSelf)
        {
            CloseAllOptionPanels();
            waitingForEscConfirm = false;
            pausePanel.SetActive(true);
            isPaused = true;
            return;
        }

        // 4️⃣ 옵션 패널 안 열려 있으면 pausePanel 토글
        isPaused = !isPaused;
        pausePanel.SetActive(isPaused);
    }

    void CloseAllOptionPanels()
    {
        optionPanel_Sound.SetActive(false);
        optionPanel_Key.SetActive(false);
        optionPanel_Setting.SetActive(false);
    }

    /* ================= Pause 버튼 기능 ================= */
    public void ContinueGame()
    {
        isPaused = false;
        pausePanel.SetActive(false);
    }

    public void OpenOption()
    {
        OpenSoundPanel();
        pausePanel.SetActive(false);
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

    /* ================= Home / Exit ================= */
    public void GoHome()
    {
        isPaused = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene("Main");
    }

    public void ExitGame()
    {
        LeavePausePanel.SetActive(true);
    }

    public void ExitYes()
    {
        EditorApplication.isPlaying = false;
        Application.Quit();
    }

    public void ExitNo()
    {
        LeavePausePanel.SetActive(false);
    }

    public void HomeGame()
    {
        HomePausePanel.SetActive(true);
    }

    public void HomeYes()
    {
        SceneManager.LoadScene("Main");
    }

    public void HomeNo()
    {
        HomePausePanel.SetActive(false);
    }
}
