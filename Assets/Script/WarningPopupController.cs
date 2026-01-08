using UnityEngine;

public class WarningPopupController : MonoBehaviour
{
    public static WarningPopupController Instance;
    public GameObject warningPopup;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    /// <summary>
    /// 경고창 켜기
    /// </summary>
    public void Show()
    {
        if (warningPopup != null)
            warningPopup.SetActive(true);
    }

    /// <summary>
    /// 경고창 끄기
    /// </summary>
    public void Hide()
    {
        if (warningPopup != null)
            warningPopup.SetActive(false);
    }

    /// <summary>
    /// 경고창이 켜져 있는지 확인
    /// </summary>
    /// <returns></returns>
    public bool IsOpen()
    {
        return warningPopup != null && warningPopup.activeSelf;
    }
}