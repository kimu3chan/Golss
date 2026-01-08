using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathPanelManager : MonoBehaviour
{
    public GameObject deathPanel; // 죽은 화면 패널

    // Continue 버튼 → 기본 게임 화면으로 돌아가기
    public void OnContinue()
    {
        SceneManager.LoadScene("Main");
        deathPanel.SetActive(false);
    }

    public void OnStop()
    {
        Debug.Log("게임 종료");
        Application.Quit();
        EditorApplication.isPlaying = false;
    }
}