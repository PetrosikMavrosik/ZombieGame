using Unity.Cinemachine;
using UnityEngine;

public class CameraBobRecoilEffect : CinemachineExtension
{
    [Header("Отдача")]
    public float recoilSnapSpeed = 30f;  // как резко камеру подбрасывает вверх
    public float recoilReturnSpeed = 6f; // как быстро камера опускается обратно
    public float maxRecoil = 8f;         // потолок в градусах

    private float _recoilTarget;
    private float _recoilCurrent;

    public void AddRecoil(float degrees)
    {
        _recoilTarget = Mathf.Min(_recoilTarget + degrees, maxRecoil);
    }

    private void Update()
    {
        if (!Application.isPlaying)
        {
            return;
        }

        float dt = Time.deltaTime;
        _recoilTarget = Mathf.Lerp(_recoilTarget, 0f, 1f - Mathf.Exp(-recoilReturnSpeed * dt));
        _recoilCurrent = Mathf.Lerp(_recoilCurrent, _recoilTarget, 1f - Mathf.Exp(-recoilSnapSpeed * dt));
    }

    protected override void PostPipelineStageCallback(
        CinemachineVirtualCameraBase vcam,
        CinemachineCore.Stage stage,
        ref CameraState state,
        float deltaTime)
    {
        if (stage != CinemachineCore.Stage.Finalize) return;

        state.OrientationCorrection = state.OrientationCorrection * Quaternion.Euler(-_recoilCurrent, 0f, 0f);
    }
}