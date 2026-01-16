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

    [HideInInspector] public bool isPaused;
    private bool waitingForEscConfirm = false;

    void Start() => SetPauseState(false);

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
                SetPauseState(true);
                return;
            }
        }

        if (optionPanel_Sound.activeSelf || optionPanel_Key.activeSelf || optionPanel_Setting.activeSelf)
        {
            CloseAllOptionPanels();
            waitingForEscConfirm = false;
            SetPauseState(true);
            return;
        }

        SetPauseState(!isPaused);
    }

    void CloseAllOptionPanels()
    {
        optionPanel_Sound.SetActive(false);
        optionPanel_Key.SetActive(false);
        optionPanel_Setting.SetActive(false);
    }

    void SetPauseState(bool pause)
    {
        isPaused = pause;
        pausePanel.SetActive(pause);
        Time.timeScale = pause ? 0f : 1f;

        Cursor.visible = pause;
        Cursor.lockState = pause ? CursorLockMode.None : CursorLockMode.Locked;
    }

    public void OpenOption() => OpenSoundPanel();
    public void OpenSoundPanel()
    {
        optionPanel_Sound.SetActive(true);
        optionPanel_Key.SetActive(false);
        optionPanel_Setting.SetActive(false);
        pausePanel.SetActive(false);
        SetPauseState(true);
    }

    public void OpenKeyPanel()
    {
        optionPanel_Key.SetActive(true);
        optionPanel_Sound.SetActive(false);
        optionPanel_Setting.SetActive(false);
        SetPauseState(true);
    }

    public void OpenSettingPanel()
    {
        optionPanel_Setting.SetActive(true);
        optionPanel_Sound.SetActive(false);
        optionPanel_Key.SetActive(false);
        SetPauseState(true);
        // ⚡ FPS/Shadow OnEnable에서 SettingData 값 초기화
    }

    public void GoHome()
    {
        // 씬 전환 전에 커서 보이게 설정
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        Time.timeScale = 1f;
        SceneManager.LoadScene("Main");
    }

    public void ExitGame() => LeavePausePanel.SetActive(true);
    public void ExitYes()
    {
        SetPauseState(false);

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
    Application.Quit();
#endif
    }

    public void ExitNo() => LeavePausePanel.SetActive(false);

    public void HomeGame() => HomePausePanel.SetActive(true);
    public void HomeYes()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        Time.timeScale = 1f;
        SceneManager.LoadScene("Main");
    }
    public void HomeNo() => HomePausePanel.SetActive(false);

    public void ReplayGame() => SetPauseState(false);
    
}
