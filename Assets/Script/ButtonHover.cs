using UnityEngine;

public class ButtonHover : MonoBehaviour
{
    public GameObject WhiteImage;

    public void EnterMouse()
    {
        WhiteImage.SetActive(true);
    }
    
    public void ExitMouse()
    {
        WhiteImage.SetActive(false);
    }
}
