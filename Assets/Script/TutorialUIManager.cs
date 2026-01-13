using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class TutorialUIManager : MonoBehaviour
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
    private bool waitingForEscConfirm = false;

    void Start()
    {
        ResumeGameState(); // 튜토리얼 시작 시 게임 상태
    }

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
                pausePanel.SetActive(true);
                isPaused = true;
                PauseGameState();
                return;
            }
        }

        if (optionPanel_Sound.activeSelf || optionPanel_Key.activeSelf || optionPanel_Setting.activeSelf)
        {
            CloseAllOptionPanels();
            waitingForEscConfirm = false;
            pausePanel.SetActive(true);
            isPaused = true;
            PauseGameState();
            return;
        }

        isPaused = !isPaused;
        pausePanel.SetActive(isPaused);
        if (isPaused) PauseGameState();
        else ResumeGameState();
    }

    void CloseAllOptionPanels()
    {
        optionPanel_Sound.SetActive(false);
        optionPanel_Key.SetActive(false);
        optionPanel_Setting.SetActive(false);
    }

    /* ================= 게임 상태 제어 ================= */
    void PauseGameState()
    {
        Time.timeScale = 0f;
        UnlockCursor();
    }

    void ResumeGameState()
    {
        Time.timeScale = 1f;
        LockCursor();
    }

    void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    /* ================= 옵션 패널 열기 ================= */
    public void OpenOption()
    {
        OpenSoundPanel();
        pausePanel.SetActive(false);
        PauseGameState();
    }

    public void OpenSoundPanel()
    {
        optionPanel_Sound.SetActive(true);
        optionPanel_Key.SetActive(false);
        optionPanel_Setting.SetActive(false);
        PauseGameState();
    }

    public void OpenKeyPanel()
    {
        optionPanel_Key.SetActive(true);
        optionPanel_Sound.SetActive(false);
        optionPanel_Setting.SetActive(false);
        PauseGameState();
    }

    public void OpenSettingPanel()
    {
        optionPanel_Setting.SetActive(true);
        optionPanel_Sound.SetActive(false);
        optionPanel_Key.SetActive(false);
        PauseGameState();
        // ⚡ 드롭다운 초기화 제거
        // FPSManager/ShadowManager OnEnable에서 SettingData 값 읽음
    }

    /* ================= Home / Exit / Replay ================= */
    public void GoHome()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene("Main");
    }

    public void ExitGame()
    {
        LeavePausePanel.SetActive(true);
    }

    public void ExitYes()
    {
        Time.timeScale = 1f;
        UnityEditor.EditorApplication.isPlaying = false;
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
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene("Main");
    }

    public void HomeNo()
    {
        HomePausePanel.SetActive(false);
    }

    public void ReplayGame()
    {
        Time.timeScale = 1f;
        isPaused = false;
        pausePanel.SetActive(false);
    }
}
