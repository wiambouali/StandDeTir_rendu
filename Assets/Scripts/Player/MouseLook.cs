using UnityEngine;
using UnityEngine.InputSystem;

public class MouseLook : MonoBehaviour
{
    [SerializeField] private Transform body;
    [SerializeField] private Transform head;
    [SerializeField] private InputAction lookAction = new InputAction("Look", InputActionType.Value, "<Pointer>/delta");
    [SerializeField] private float sensitivity = 0.12f;
    [SerializeField] private float maxYaw = 75f;
    [SerializeField] private float minPitch = -35f;
    [SerializeField] private float maxPitch = 45f;

    private float yaw;
    private float pitch;

    private void Awake()
    {
        bool ok = Require.Field(this, body, nameof(body)) & Require.Field(this, head, nameof(head));
        if (!ok)
        {
            enabled = false;
        }
    }

    private void OnEnable()
    {
        lookAction.Enable();
        RoundTimer.RoundOver += OnRoundOver;
    }

    private void OnDisable()
    {
        lookAction.Disable();
        RoundTimer.RoundOver -= OnRoundOver;
    }

    private void Update()
    {
        if (Cursor.lockState != CursorLockMode.Locked)
        {
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
            return;
        }

        Vector2 delta = lookAction.ReadValue<Vector2>() * sensitivity;
        yaw = Mathf.Clamp(yaw + delta.x, -maxYaw, maxYaw);
        pitch = Mathf.Clamp(pitch - delta.y, minPitch, maxPitch);

        body.localRotation = Quaternion.Euler(0f, yaw, 0f);
        head.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    private void OnRoundOver()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        enabled = false;
    }
}
