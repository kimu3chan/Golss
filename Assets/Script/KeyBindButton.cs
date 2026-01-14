using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class KeyBindButton : MonoBehaviour
{
    public string actionName;
    public TMP_Text keyText;

    void Start()
    {
        if (KeyRebindUIManager.Instance == null)
        {
            Debug.LogError("KeyRebindUIManager.Instance가 null임");
            return;
        }

        KeyRebindUIManager.Instance.RegisterButton(actionName, this);
        UpdateTextFromAction();
    }


    public void StartRebind()
    {
        if (KeyRebindUIManager.Instance.IsRebinding())
            return;

        keyText.text = "Press key...";
        KeyRebindUIManager.Instance.StartRebind(actionName);
    }

    void UpdateTextFromAction()
    {
        var manager = KeyRebindUIManager.Instance;
        if (manager == null) return;

        var action = manager.InputActions.FindAction(actionName, false);
        if (action == null)
        {
            Debug.LogWarning($"Action '{actionName}' 없음");
            keyText.text = "None";
            return;
        }

        keyText.text = manager.GetReadableBinding(action);
    }



    public void UpdateText(string text)
    {
        keyText.text = text;
    }
}