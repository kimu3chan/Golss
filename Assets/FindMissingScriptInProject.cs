// Project 창 전체 프리팹 검사 (Editor Script)
using UnityEngine;
using UnityEditor;

public class FindMissingScriptsInProject
{
    [MenuItem("Tools/Find Missing Scripts in Project")]
    static void FindMissingInProject()
    {
        string[] guids = AssetDatabase.FindAssets("t:Prefab");
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            Component[] comps = prefab.GetComponentsInChildren<Component>(true);
            for (int i = 0; i < comps.Length; i++)
            {
                if (comps[i] == null)
                {
                    Debug.Log($"Missing script in prefab: {path}", prefab);
                }
            }
        }
        Debug.Log("Project scan done.");
    }
}