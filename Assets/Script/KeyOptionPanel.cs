using UnityEngine;

public class KeyOptionPanel : MonoBehaviour
{
    public GameObject pausePanel;
    public GameObject optionPanel_Sound;
    public GameObject optionPanel_Setting;
    public GameObject keyOptionPanel;

    public void OnClickXButton()
    {
        if (KeyRebindUIManager.Instance.HasNoneBinding())
        {
            WarningPopupController.Instance.Show();
            return;
        }

        keyOptionPanel.SetActive(false);
        optionPanel_Sound.SetActive(false);
        optionPanel_Setting.SetActive(false);
        pausePanel.SetActive(true);
    }
}