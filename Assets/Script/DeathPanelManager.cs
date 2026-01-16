#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathPanelManager : MonoBehaviour
{
    public GameObject deathPanel;

    public void OnContinue()
    {
        SceneManager.LoadScene("Main");
        deathPanel.SetActive(false);
    }

    public void OnStop()
    {
        Debug.Log("게임 종료");

#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}