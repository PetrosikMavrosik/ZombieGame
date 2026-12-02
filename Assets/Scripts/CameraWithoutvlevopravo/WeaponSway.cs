using UnityEngine;

public class WeaponSway : MonoBehaviour
{
    [Header("Ссылки")]
    [Tooltip("Камера, за поворотом которой следим (povcamera)")]
    public Transform lookSource;

    [Tooltip("Необязательно: нужен для наклона при движении боком")]
    public CharacterController characterController;

    [Header("Поворот за камерой")]
    public float lookSwayAmount = 0.01f; // градусов отклонения на каждый градус/сек поворота
    public float maxLookSway = 3f;       // потолок отклонения, градусов

    [Header("Наклон при движении боком")]
    public float strafeRollAmount = 0.4f; // градусов на каждый м/с бокового движения
    public float maxStrafeRoll = 3f;

    [Header("Плавность")]
    public float followSpeed = 8f; // больше значение: оружие быстрее догоняет и возвращается

    private Quaternion _restRotation;
    private float _prevPitch;
    private float _prevYaw;
    private bool _initialized;
    private Vector3 _offset; // x - наклон вверх-вниз, y - поворот вбок, z - крен

    private void Awake()
    {
        _restRotation = transform.localRotation;
    }

    private void OnEnable()
    {
        _initialized = false;
    }

    private void LateUpdate()
    {
        if (lookSource == null)
        {
            return;
        }

        float dt = Time.deltaTime;

        if (dt <= 0f)
        {
            return;
        }

        Vector3 angles = lookSource.eulerAngles;

        if (!_initialized)
        {
            _prevPitch = angles.x;
            _prevYaw = angles.y;
            _initialized = true;
            return;
        }

        float pitchSpeed = Mathf.DeltaAngle(_prevPitch, angles.x) / dt;
        float yawSpeed = Mathf.DeltaAngle(_prevYaw, angles.y) / dt;

        _prevPitch = angles.x;
        _prevYaw = angles.y;

        float targetPitch = Mathf.Clamp(pitchSpeed * lookSwayAmount, -maxLookSway, maxLookSway);
        float targetYaw = Mathf.Clamp(yawSpeed * lookSwayAmount, -maxLookSway, maxLookSway);
        float targetRoll = 0f;

        if (characterController != null)
        {
            float lateralSpeed = Vector3.Dot(characterController.velocity, lookSource.right);
            targetRoll = Mathf.Clamp(-lateralSpeed * strafeRollAmount, -maxStrafeRoll, maxStrafeRoll);
        }

        // Формула с Exp не зависит от FPS, в отличие от Lerp(a, b, speed * dt).
        float t = 1f - Mathf.Exp(-followSpeed * dt);
        _offset = Vector3.Lerp(_offset, new Vector3(targetPitch, targetYaw, targetRoll), t);

        transform.localRotation = _restRotation * Quaternion.Euler(_offset);
    }
}