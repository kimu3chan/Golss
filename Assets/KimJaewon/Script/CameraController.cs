using UnityEngine;
using UnityEngine.InputSystem;
using Cinemachine;

public class CameraController : MonoBehaviour
{
    public CinemachineVirtualCamera vcam;
    public InputActionReference lookAction;
    [Range(0.1f, 5f)] public float sensitivity = 1f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnEnable()
    {
        if (lookAction != null)
            lookAction.action.Enable();
    }

    private void OnDisable()
    {
        if (lookAction != null)
            lookAction.action.Disable();
    }

    void Update()
    {
        if (lookAction == null || vcam == null)
            return;

        Vector2 lookInput = lookAction.action.ReadValue<Vector2>();

        var pov = vcam.GetCinemachineComponent<CinemachinePOV>();
        if (pov == null)
            return;

        pov.m_HorizontalAxis.m_InputAxisValue = lookInput.x * sensitivity;
        pov.m_VerticalAxis.m_InputAxisValue = lookInput.y * sensitivity;
    }
}