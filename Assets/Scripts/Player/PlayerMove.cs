using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    [SerializeField] private CharacterController _characterController;
    [SerializeField] private CinemachineCamera _cinCam;
    [SerializeField] private CameraDashTiltEffect _camEffect;
    [SerializeField] private CameraBobRecoilEffect _bobEffect;
    [SerializeField] private WeaponController weaponController;

    private Vector2 _move;
    public float currentspeed;
    public float walkspeed;
    public float runspeed;

    [Header("Dash settings")]
    public float dashSpeed = 15f;       // скорость толчка
    public float dashDecayTime = 0.3f;  // за сколько секунд скорость дэша плавно упадёт до нуля
    public float dashCooldown = 2f;     // кулдаун между дэшами

    public Transform groundCheck;
    public float groundDistance = 0.3f;
    public LayerMask groundMask;
    private readonly float gravity = -9.81f;

    private Vector3 velocity;
    private bool isGrounded;
    private bool sprintPressed;
    private bool dashOnCooldown;

    private Vector3 dashVelocity;
    private Vector3 dashVelocityRef;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        currentspeed = walkspeed;
    }

    public void OnReload(InputValue val)
    {
        if (val.isPressed && weaponController != null)
        {
            weaponController.Reload();
        }
    }

    public void OnMove(InputValue val)
    {
        _move = val.Get<Vector2>();
    }

    public void OnSprint(InputValue val)
    {
        sprintPressed = val.isPressed;
    }

    public void OnDash(InputValue val)
    {
        if (val.isPressed && !dashOnCooldown)
        {
            Vector3 dashDirection = GetForward() * _move.y + GetRight() * _move.x;

            // если нет ввода направления - дэшим вперёд по камере
            if (dashDirection.sqrMagnitude < 0.01f)
            {
                dashDirection = GetForward();
            }

            dashDirection = dashDirection.normalized;
            dashVelocity = dashDirection * dashSpeed;

            _camEffect?.TriggerDashTilt(dashDirection, _cinCam.transform);

            StartCoroutine(DashCooldown());
        }
    }

    private System.Collections.IEnumerator DashCooldown()
    {
        dashOnCooldown = true;
        yield return new WaitForSeconds(dashCooldown);
        dashOnCooldown = false;
    }

    private void Update()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
        currentspeed = sprintPressed && isGrounded ? runspeed : walkspeed;

        Vector3 targetMovement = GetForward() * _move.y + GetRight() * _move.x;
        targetMovement = Vector3.ClampMagnitude(targetMovement, 1f) * currentspeed;
        if (isGrounded && velocity.y < 0f)
        {
            velocity.y = -2f;
        }

        velocity.y += gravity * Time.deltaTime;

        // плавное затухание скорости дэша до нуля
        dashVelocity = Vector3.SmoothDamp(
            dashVelocity,
            Vector3.zero,
            ref dashVelocityRef,
            dashDecayTime,
            Mathf.Infinity,
            Time.deltaTime);

        _camEffect?.SetTiltInput(_move.x);
        Vector3 flatVelocity = _characterController.velocity;
        flatVelocity.y = 0f;
        _characterController.Move((targetMovement + dashVelocity + velocity) * Time.deltaTime);
    }

    private Vector3 GetForward()
    {
        Vector3 forward = _cinCam.transform.forward;
        forward.y = 0;
        return forward.normalized;
    }

    private Vector3 GetRight()
    {
        Vector3 right = _cinCam.transform.right;
        right.y = 0;
        return right.normalized;
    }
}