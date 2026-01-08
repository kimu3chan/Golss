using UnityEngine;
using TMPro;

public class FPSDisplay : MonoBehaviour
{
    public TMP_Text fpsText;  // 연결할 TextMeshPro 텍스트
    private float deltaTime = 0.0f;

    void Update()
    {
        // 프레임 시간 측정
        deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;

        // FPS 계산
        float fps = 1.0f / deltaTime;

        // 텍스트에 표시 (소수점 1자리)
        fpsText.text = string.Format("{0:0}", fps);
    }
}