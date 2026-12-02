using UnityEngine;
using Unity.Cinemachine;

[AddComponentMenu("")]
public class CameraDashTiltEffect : CinemachineExtension
{
    [Header("Move Tilt")]
    public float maxTiltAngle = 5f;
    public float tiltSmoothTime = 0.15f;

    [Header("Dash Tilt Boost")]
    public float dashTiltBoostAmount = 8f;     // на сколько градусов усилить наклон в момент дэша
    public float dashTiltRiseTime = 0.1f;      // за сколько секунд буст плавно нарастёт до цели
    public float dashTiltRecoveryTime = 0.3f;  // за сколько секунд цель буста плавно уйдёт обратно к нулю

    private float _tiltInput;
    private float _currentTilt;
    private float _tiltVelocity;

    private float _dashTiltBoostTarget;   // куда стремится буст (сама плавно спадает к 0)
    private float _dashTiltBoostTargetVel;
    private float _dashTiltBoost;         // текущее значение буста (плавно догоняет target)
    private float _dashTiltBoostVel;

    public void SetTiltInput(float horizontalInput)
    {
        _tiltInput = horizontalInput;
    }

    // вызывается один раз в момент дэша
    public void TriggerDashTilt(Vector3 dashDirectionWorld, Transform cameraTransform)
    {
        float rightAmount = Vector3.Dot(dashDirectionWorld.normalized, cameraTransform.right);

        // задаём цель - сам буст поедет к ней плавно, а не прыгнет
        _dashTiltBoostTarget = -rightAmount * dashTiltBoostAmount;
    }

    protected override void PostPipelineStageCallback(
        CinemachineVirtualCameraBase vcam,
        CinemachineCore.Stage stage,
        ref CameraState state,
        float deltaTime)
    {
        if (stage != CinemachineCore.Stage.Finalize) return;

        float dt = deltaTime > 0 ? deltaTime : Time.deltaTime;

        // обычный наклон от направления движения
        float targetTilt = -_tiltInput * maxTiltAngle;
        _currentTilt = Mathf.SmoothDamp(_currentTilt, targetTilt, ref _tiltVelocity, tiltSmoothTime, Mathf.Infinity, dt);

        // цель буста сама плавно тает к нулю после дэша
        _dashTiltBoostTarget = Mathf.SmoothDamp(_dashTiltBoostTarget, 0f, ref _dashTiltBoostTargetVel, dashTiltRecoveryTime, Mathf.Infinity, dt);

        // текущий буст плавно догоняет эту тающую цель
        _dashTiltBoost = Mathf.SmoothDamp(_dashTiltBoost, _dashTiltBoostTarget, ref _dashTiltBoostVel, dashTiltRiseTime, Mathf.Infinity, dt);

        float totalTilt = _currentTilt + _dashTiltBoost;

        Quaternion tiltRotation = Quaternion.AngleAxis(totalTilt, state.RawOrientation * Vector3.forward);
        state.RawOrientation = tiltRotation * state.RawOrientation;
    }
}