using UnityEngine;
using Unity.Cinemachine;

namespace Feedbacks.Contexts
{
    [CreateAssetMenu(fileName = "Impulse_FeedbackData", menuName = "SO/Feedbacks/ImpulseData", order = 0)]
    public class ImpulseFeedbackDataSO : ScriptableObject
    {
        [Header("Default Value")] 
        [Tooltip("추가되는 힘")] public float impulseForce = 1;
        [Tooltip("진동의 크기")] public float amplitudeGain;
        [Tooltip("진동의 속도")] public float frequencyGain;
        
        [Header("Time Envelope")]
        [Tooltip("최대치에 도달하는 시간")] public float attackTime;
        [Tooltip("최대치까지의 커브")] public AnimationCurve attackShape;
        [Tooltip("최대 진동이 유지되는 시간")] public float sustain;
        [Tooltip("진동이 서서히 멈추는 시간")] public float decayTime;
        [Tooltip("진동이 서서히 멈추는 커브")] public AnimationCurve decayShape;

        [Header("Directional Camera Punch")]
        [Tooltip("Legacy 노이즈와 별개로 적중 순간 공격 방향으로 짧은 카메라 킥을 추가합니다.")]
        public bool useDirectionalPunch;
        [Tooltip("방향성 카메라 킥의 이동 강도입니다. Perspective에서는 작은 값부터 조정하세요.")]
        [Min(0f)] public float directionalPunchForce = 0.05f;
        [Min(0.001f)] public float directionalPunchDuration = 0.045f;
        public CinemachineImpulseDefinition.ImpulseShapes directionalPunchShape =
            CinemachineImpulseDefinition.ImpulseShapes.Recoil;
        [Tooltip("음수 값은 화면 아래쪽으로 충격을 섞습니다.")]
        [Range(-1f, 1f)] public float directionalPunchVerticalBias = -0.1f;
    }
}
