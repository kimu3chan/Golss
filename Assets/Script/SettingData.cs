using UnityEngine;

public class SettingData : MonoBehaviour
{
    public static SettingData Instance;

    public int fpsIndex = 0;
    public int shadowIndex = 0;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // 씬 전환 시 유지
        }
        else
        {
            Destroy(gameObject);
        }
    }
}