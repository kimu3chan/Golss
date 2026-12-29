#if UNITY_EDITOR
using UnityEditor;
#endif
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
                pausePanel.SetActive(true);
                isPaused = true;
                PauseTime();
                return;
            }
        }

        if (optionPanel_Sound.activeSelf || optionPanel_Key.activeSelf || optionPanel_Setting.activeSelf)
        {
            CloseAllOptionPanels();
            waitingForEscConfirm = false;
            pausePanel.SetActive(true);
            isPaused = true;
            PauseTime();
            return;
        }

        // Pause 토글
        isPaused = !isPaused;
        pausePanel.SetActive(isPaused);
        if (isPaused) PauseTime();
        else ResumeTime();
    }

    void CloseAllOptionPanels()
    {
        optionPanel_Sound.SetActive(false);
        optionPanel_Key.SetActive(false);
        optionPanel_Setting.SetActive(false);
    }

    void PauseTime() => Time.timeScale = 0f;
    void ResumeTime() => Time.timeScale = 1f;

    /* ================= 옵션 패널 열기 ================= */
    public void OpenOption()
    {
        OpenSoundPanel();
        pausePanel.SetActive(false);
        PauseTime();
    }

    public void OpenSoundPanel()
    {
        optionPanel_Sound.SetActive(true);
        optionPanel_Key.SetActive(false);
        optionPanel_Setting.SetActive(false);
        PauseTime();
    }

    public void OpenKeyPanel()
    {
        optionPanel_Key.SetActive(true);
        optionPanel_Sound.SetActive(false);
        optionPanel_Setting.SetActive(false);
        PauseTime();
    }

    public void OpenSettingPanel()
    {
        optionPanel_Setting.SetActive(true);
        optionPanel_Sound.SetActive(false);
        optionPanel_Key.SetActive(false);
        PauseTime();

        // ⚡ 드롭다운 초기화 제거
        // FPSManager/ShadowManager OnEnable에서 SettingData 값을 읽어서 표시
    }

    /* ================= 홈 / 종료 / Replay ================= */
    public void GoHome()
    {
        ResumeTime();
        SceneManager.LoadScene("Main");
    }

    public void ExitGame()
    {
        LeavePausePanel.SetActive(true);
    }

    public void ExitYes()
    {
        ResumeTime();

#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
    Application.Quit();
#endif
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
        ResumeTime();
        SceneManager.LoadScene("Main");
    }

    public void HomeNo()
    {
        HomePausePanel.SetActive(false);
    }

    public void ReplayGame()
    {
        ResumeTime();
        isPaused = false;          // ⚡ 중요: isPaused 동기화
        pausePanel.SetActive(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
