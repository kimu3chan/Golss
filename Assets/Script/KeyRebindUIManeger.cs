using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class KeyRebindUIManager : MonoBehaviour
{
    public static KeyRebindUIManager Instance;

    [SerializeField] private InputActionAsset inputActions;

    private InputActionRebindingExtensions.RebindingOperation rebindingOperation;
    private Dictionary<string, KeyBindButton> buttons = new();

    public InputActionAsset InputActions => inputActions;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        UpdateAllButtonTexts();
    }

    public void RegisterButton(string actionName, KeyBindButton button)
    {
        buttons[actionName] = button;
    }

    public bool IsRebinding()
    {
        return rebindingOperation != null;
    }

    // 🔹 실제 리바인딩 가능한 바인딩 인덱스 찾기
    int GetRebindableBindingIndex(InputAction action)
    {
        for (int i = 0; i < action.bindings.Count; i++)
        {
            if (action.bindings[i].isComposite) continue;
            if (action.bindings[i].isPartOfComposite) continue;
            return i;
        }
        return -1;
    }

    public void StartRebind(string actionName)
    {
        var action = inputActions.FindAction(actionName);
        if (action == null) return;

        int bindingIndex = GetRebindableBindingIndex(action);
        if (bindingIndex == -1) return;

        action.Disable();

        rebindingOperation = action
            .PerformInteractiveRebinding(bindingIndex)
            .OnComplete(op =>
            {
                action.Enable();
                op.Dispose();
                rebindingOperation = null;

                HandleDuplicateBindings(actionName);
                UpdateAllButtonTexts();
            });

        rebindingOperation.Start();
    }

    void HandleDuplicateBindings(string changedAction)
    {
        var targetAction = inputActions.FindAction(changedAction);
        if (targetAction == null) return;

        int targetIndex = GetRebindableBindingIndex(targetAction);
        if (targetIndex == -1) return;

        string newPath = targetAction.bindings[targetIndex].effectivePath;

        foreach (var map in inputActions.actionMaps)
        {
            foreach (var action in map.actions)
            {
                if (action.name == changedAction) continue;

                for (int i = 0; i < action.bindings.Count; i++)
                {
                    if (action.bindings[i].effectivePath == newPath)
                    {
                        action.ApplyBindingOverride(i, "");
                    }
                }
            }
        }
    }

    void UpdateAllButtonTexts()
    {
        foreach (var pair in buttons)
        {
            var action = inputActions.FindAction(pair.Key);
            if (action == null) continue;

            pair.Value.UpdateText(GetReadableBinding(action));
        }
    }

    // 🔹 UI에 표시할 키 문자열
    public string GetReadableBinding(InputAction action)
    {
        int index = GetRebindableBindingIndex(action);
        if (index == -1) return "None";

        string path = action.bindings[index].effectivePath;
        if (string.IsNullOrEmpty(path)) return "None";

        if (path.Contains("leftButton")) return "LMB";
        if (path.Contains("rightButton")) return "RMB";
        if (path.Contains("middleButton")) return "MMB";

        return InputControlPath.ToHumanReadableString(
            path,
            InputControlPath.HumanReadableStringOptions.OmitDevice
        );
    }

    public bool HasNoneBinding()
    {
        foreach (var map in inputActions.actionMaps)
        {
            foreach (var action in map.actions)
            {
                int index = GetRebindableBindingIndex(action);
                if (index == -1) return true;
                if (string.IsNullOrEmpty(action.bindings[index].effectivePath)) return true;
            }
        }
        return false;
    }
}
