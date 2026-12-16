using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCameraController : MonoBehaviour
{
    private const float MinimumFacingDirectionSqrMagnitude = 0.001f;

    [Header("Alvo")]
    public Transform target;
    public Vector3 lookOffset = new Vector3(0f, 1.5f, 0f);

    [Header("Camera")]
    public float distance = 6f;
    public float minPitch = -20f;
    public float maxPitch = 65f;

    [Header("Mouse")]
    public float mouseSensitivity = 0.15f;

    [Header("Suavizacao")]
    public float followSmoothTime = 0.08f;

    private float yaw;
    private float pitch;
    private Vector3 followVelocity;
    private InputAction lookAction;
    private bool mouseLookEnabled = true;

    private void Awake()
    {
        if (InputSystem.actions == null)
        {
            Debug.LogError("Nenhum asset de Input Actions esta configurado.", this);
            return;
        }

        lookAction = InputSystem.actions.FindAction("Look", false);
        if (lookAction == null)
            Debug.LogError("A acao Look nao foi encontrada.", this);
    }

    private void OnEnable()
    {
        if (lookAction != null)
            lookAction.Enable();

        mouseLookEnabled = true;
    }

    private void Start()
    {
        Vector3 angles = transform.eulerAngles;
        yaw = angles.y;
        pitch = angles.x > 180f ? angles.x - 360f : angles.x;

        if (Application.isFocused)
            CapturarCursor();
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            mouseLookEnabled = false;
            LiberarCursor();
            return;
        }

        if (Mouse.current != null &&
            Cursor.lockState != CursorLockMode.Locked &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            mouseLookEnabled = true;
            CapturarCursor();
        }

        if (!mouseLookEnabled || !Application.isFocused || lookAction == null)
            return;

        Vector2 mouseDelta = lookAction.ReadValue<Vector2>();
        yaw += mouseDelta.x * mouseSensitivity;
        pitch = Mathf.Clamp(
            pitch - mouseDelta.y * mouseSensitivity,
            minPitch,
            maxPitch);
    }

    private void LateUpdate()
    {
        if (target == null)
            return;

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 focusPoint = target.position + lookOffset;
        Vector3 desiredPosition = focusPoint - rotation * Vector3.forward * distance;

        transform.position = Vector3.SmoothDamp(
            transform.position,
            desiredPosition,
            ref followVelocity,
            followSmoothTime);
        transform.rotation = rotation;

        Vector3 facingDirection = transform.forward;
        facingDirection.y = 0f;
        if (facingDirection.sqrMagnitude > MinimumFacingDirectionSqrMagnitude)
            target.rotation = Quaternion.LookRotation(facingDirection, Vector3.up);
    }

    private void OnDisable()
    {
        if (lookAction != null)
            lookAction.Disable();

        LiberarCursor();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus && isActiveAndEnabled)
        {
            mouseLookEnabled = true;
            CapturarCursor();
        }
        else
        {
            mouseLookEnabled = false;
            LiberarCursor();
        }
    }

    private static void CapturarCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private static void LiberarCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
