using UnityEngine;

public class SettingData : MonoBehaviour
{
    public static SettingData Instance;

    public int shadowIndex = 0; // Shadow Dropdown index
    public int fpsIndex = 0;    // FPS Dropdown index

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}