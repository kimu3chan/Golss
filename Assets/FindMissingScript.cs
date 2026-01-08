using UnityEngine;
using UnityEditor;

public class FindMissingScripts : EditorWindow
{
    [MenuItem("Tools/Find Missing Scripts in Scene")]
    public static void ShowWindow()
    {
        GetWindow(typeof(FindMissingScripts));
    }

    void OnGUI()
    {
        if (GUILayout.Button("Find Missing Scripts"))
        {
            FindMissing();
        }
    }

    static void FindMissing()
    {
        int goCount = 0, compCount = 0, missingCount = 0;
        GameObject[] gos = GameObject.FindObjectsOfType<GameObject>();

        foreach (GameObject go in gos)
        {
            goCount++;
            Component[] comps = go.GetComponents<Component>();
            for (int i = 0; i < comps.Length; i++)
            {
                compCount++;
                if (comps[i] == null)
                {
                    missingCount++;
                    Debug.Log($"Missing script in GameObject: {GetFullPath(go)}", go);
                }
            }
        }

        Debug.Log($"Searched {goCount} GameObjects, {compCount} Components, found {missingCount} missing scripts");
    }

    static string GetFullPath(GameObject go)
    {
        string path = go.name;
        Transform current = go.transform;
        while (current.parent != null)
        {
            current = current.parent;
            path = current.name + "/" + path;
        }
        return path;
    }
}