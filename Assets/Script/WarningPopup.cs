using UnityEngine;

public class WarningPopup : MonoBehaviour
{
    public void OnClickXButton()
    {
        WarningPopupController.Instance.Hide();
    }
}