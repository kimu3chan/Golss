using UnityEngine;
using System.Collections.Generic;

public class BossAnimationSFX : MonoBehaviour
{
    [System.Serializable]
    public class SFXData
    {
        public string key;
        public AudioClip clip;
        [Range(0f, 1f)] public float volume = 1f;
    }

    [Header("Boss SFX 리스트")]
    public SFXData[] sfxList;

    // 빠른 검색을 위한 Dictionary 캐싱
    private Dictionary<string, SFXData> sfxDictionary;

    void Awake()
    {
        sfxDictionary = new Dictionary<string, SFXData>();

        // key 중복 여부 체크하고 Dictionary 등록
        foreach (var sfx in sfxList)
        {
            if (!sfxDictionary.ContainsKey(sfx.key))
            {
                sfxDictionary.Add(sfx.key, sfx);
            }
            else
            {
                Debug.LogWarning($"[BossAnimationSFX] 중복된 SFX key 발견: {sfx.key}");
            }
        }
    }

    // 애니메이션 이벤트용 함수
    public void PlaySFXEvent(string key)
    {
        if (key == null) return;

        if (sfxDictionary.TryGetValue(key, out SFXData data))
        {
            SFXManager.Instance.PlaySFX(data.clip, data.volume);
        }
        else
        {
            Debug.LogWarning($"[BossAnimationSFX] 존재하지 않는 SFX key 호출: {key}");
        }
    }
}