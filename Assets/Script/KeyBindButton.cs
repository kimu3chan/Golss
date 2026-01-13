using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class KeyBindButton : MonoBehaviour
{
    public string actionName;
    public TMP_Text keyText;

    void Start()
    {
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
        var action = KeyRebindUIManager.Instance.InputActions.FindAction(actionName);
        if (action == null)
            return;

        keyText.text = KeyRebindUIManager.Instance.GetReadableBinding(action);
    }

    public void UpdateText(string text)
    {
        keyText.text = text;
    }
}