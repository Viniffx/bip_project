using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movimento")]
    public float speed = 5f;
    public float jumpHeight = 1.2f;
    public float gravity = -20f;

    [Header("Referencias")]
    public Camera cam;
    public Animator animator;

    private const string SpeedParameter = "Speed";
    private static readonly int SpeedParameterId = Animator.StringToHash(SpeedParameter);
    private const float RotationSpeed = 720f;
    private const float AnimatorDampTime = 0.1f;

    private CharacterController characterController;
    private bool hasSpeedParameter;
    private InputAction moveAction;
    private InputAction jumpAction;
    private float verticalVelocity;
    private Vector3 movementDirection;
    private float targetYaw;
    private bool hasTargetYaw;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        if (characterController == null)
            Debug.LogError("PlayerMovement precisa de um CharacterController.", this);

        ConfigurarAnimator();

        if (InputSystem.actions == null)
        {
            Debug.LogError("Nenhum asset de Input Actions esta configurado.", this);
        }
        else
        {
            moveAction = InputSystem.actions.FindAction("Move", false);
            jumpAction = InputSystem.actions.FindAction("Jump", false);

            if (moveAction == null)
                Debug.LogError("A acao Move nao foi encontrada.", this);
            if (jumpAction == null)
                Debug.LogError("A acao Jump nao foi encontrada.", this);
        }

        if (cam == null)
        {
            cam = Camera.main;
            if (cam == null)
                Debug.LogWarning("Camera.main nao foi encontrada; o movimento usara os eixos do mundo.", this);
        }
    }

    private void OnEnable()
    {
        if (moveAction != null)
            moveAction.Enable();
        if (jumpAction != null)
            jumpAction.Enable();
    }

    private void OnDisable()
    {
        if (moveAction != null)
            moveAction.Disable();
        if (jumpAction != null)
            jumpAction.Disable();
    }

    private void Update()
    {
        if (characterController == null)
        {
            characterController = GetComponent<CharacterController>();
            if (characterController == null)
                return;
        }

        float deltaTime = Time.deltaTime;
        Vector2 input = moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;
        float cameraYaw = cam != null ? cam.transform.eulerAngles.y : 0f;
        movementDirection = Quaternion.Euler(0f, cameraYaw, 0f) *
                            new Vector3(input.x, 0f, input.y);

        if (movementDirection.sqrMagnitude > 1f)
            movementDirection.Normalize();

        if (movementDirection.sqrMagnitude > 0.001f)
        {
            targetYaw = Quaternion.LookRotation(movementDirection, Vector3.up).eulerAngles.y;
            hasTargetYaw = true;
        }

        if (animator != null && hasSpeedParameter)
            animator.SetFloat(SpeedParameterId, Mathf.Clamp01(input.magnitude), AnimatorDampTime, deltaTime);

        if (characterController.isGrounded)
        {
            if (verticalVelocity < 0f)
                verticalVelocity = -2f;

            if (jumpAction != null && jumpAction.WasPressedThisFrame())
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        verticalVelocity += gravity * deltaTime;
        Vector3 velocity = movementDirection * speed + Vector3.up * verticalVelocity;
        characterController.Move(velocity * deltaTime);
    }

    private void LateUpdate()
    {
        if (!hasTargetYaw)
            return;

        Vector3 angles = transform.eulerAngles;
        float yaw = Mathf.MoveTowardsAngle(
            angles.y,
            targetYaw,
            RotationSpeed * Time.deltaTime);
        transform.rotation = Quaternion.Euler(angles.x, yaw, angles.z);
    }

    private void ConfigurarAnimator()
    {
        Animator configuredAnimator = animator;
        if (HasSpeedParameter(configuredAnimator))
        {
            hasSpeedParameter = true;
            return;
        }

        Animator[] childAnimators = GetComponentsInChildren<Animator>(true);
        foreach (Animator candidate in childAnimators)
        {
            if (!HasSpeedParameter(candidate))
                continue;

            animator = candidate;
            hasSpeedParameter = true;
            if (configuredAnimator != null && candidate != configuredAnimator)
                Debug.LogWarning(
                    $"{name}: Animator sem Float '{SpeedParameter}' substituido pelo Animator '{candidate.name}' do Player.",
                    this);
            return;
        }

        hasSpeedParameter = false;
        if (configuredAnimator != null)
        {
            string controllerName = configuredAnimator.runtimeAnimatorController != null
                ? configuredAnimator.runtimeAnimatorController.name
                : "nenhum";
            Debug.LogWarning(
                $"{name}: o Animator usa '{controllerName}', que nao possui Float '{SpeedParameter}'. O movimento continua, mas a animacao de movimento nao sera atualizada; atribua Bip.controller.",
                this);
        }
    }

    private static bool HasSpeedParameter(Animator target)
    {
        if (target == null)
            return false;

        foreach (AnimatorControllerParameter parameter in target.parameters)
        {
            if (parameter.name == SpeedParameter &&
                parameter.type == AnimatorControllerParameterType.Float)
                return true;
        }

        return false;
    }
}
