using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ToggleTextManager : MonoBehaviour
{
    public Toggle showTextToggle;      // 토글 연결
    public TMP_Text topLeftText;       // 텍스트 연결

    private const string PREF_KEY = "ShowTopLeftText"; // PlayerPrefs key

    void Start()
    {
        // PlayerPrefs에서 저장된 값 불러오기, 기본값 false
        bool savedState = PlayerPrefs.GetInt(PREF_KEY, 0) == 1;

        // 토글과 텍스트 초기 상태 설정
        showTextToggle.isOn = savedState;
        topLeftText.gameObject.SetActive(savedState);

        // 토글 이벤트 등록
        showTextToggle.onValueChanged.AddListener(OnToggleChanged);
    }

    void OnToggleChanged(bool isOn)
    {
        // 토글 상태에 따라 텍스트 보이기/숨기기
        topLeftText.gameObject.SetActive(isOn);

        // PlayerPrefs에 저장 (1 = true, 0 = false)
        PlayerPrefs.SetInt(PREF_KEY, isOn ? 1 : 0);
        PlayerPrefs.Save(); // 즉시 저장
    }
}