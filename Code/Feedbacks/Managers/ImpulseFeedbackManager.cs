using EventSystem;
using Feedbacks.Contexts;
using Unity.Cinemachine;
using UnityEngine;

namespace Code.Feedbacks.Managers
{
    [RequireComponent(typeof(CinemachineImpulseSource))]
    public class ImpulseFeedbackManager : FeedbackManager
    {
        [SerializeField] private bool ignoreTimeScale = true;
        [Tooltip("끄면 짧은 타격 임펄스가 매번 같은 노이즈 위상에서 시작해 강도가 일정해집니다.")]
        [SerializeField] private bool randomizeSignalStart;

        private CinemachineImpulseSource source;
        private CinemachineImpulseDefinition _sourceTemplate;
        private bool _previousIgnoreTimeScale;
        
        private void Awake()
        {
            source = GetComponent<CinemachineImpulseSource>();
            _sourceTemplate = CloneDefinition(source.ImpulseDefinition);
            _sourceTemplate.Randomize = randomizeSignalStart;
            _previousIgnoreTimeScale = CinemachineImpulseManager.Instance.IgnoreTimeScale;
            CinemachineImpulseManager.Instance.IgnoreTimeScale = ignoreTimeScale;
            
            feedbackChannel.AddListener<ImpulseFeedbackEvent>(HandlePlayImpulse);
        }
        
        private void OnDestroy()
        {
            feedbackChannel.RemoveListener<ImpulseFeedbackEvent>(HandlePlayImpulse);
            CinemachineImpulseManager.Instance.IgnoreTimeScale = _previousIgnoreTimeScale;
        }
        
        private void HandlePlayImpulse(ImpulseFeedbackEvent evt)
        {
            var data = evt.impulseData;
            if (data == null)
                return;

            // LegacySignalSource는 Definition을 참조하므로 타격마다 독립시킨다.
            CinemachineImpulseDefinition definition = CloneDefinition(_sourceTemplate);
            definition.AmplitudeGain = data.amplitudeGain;
            definition.FrequencyGain = data.frequencyGain;
            definition.Randomize = randomizeSignalStart;

            var envelope = definition.TimeEnvelope;
            envelope.AttackTime = data.attackTime;
            envelope.AttackShape = data.attackShape;
            envelope.SustainTime = data.sustain;
            envelope.DecayTime = data.decayTime;
            // 키 1개의 상수 커브도 유효하다. 타격 데이터는 최대 진폭을
            // 유지하다가 끝에서 즉시 끊기 위해 이 형태를 사용한다.
            envelope.DecayShape = data.decayShape;
            definition.TimeEnvelope = envelope;

            Vector3 velocity = evt.impulseDirection.sqrMagnitude > 0f
                ? evt.impulseDirection * data.impulseForce
                : source.DefaultVelocity * data.impulseForce;

            definition.CreateEvent(source.transform.position, velocity);

            if (data.useDirectionalPunch && data.directionalPunchForce > 0f &&
                data.directionalPunchDuration > 0f)
            {
                PlayDirectionalPunch(data, velocity);
            }
        }

        private void PlayDirectionalPunch(ImpulseFeedbackDataSO data, Vector3 baseVelocity)
        {
            var definition = new CinemachineImpulseDefinition
            {
                ImpulseChannel = _sourceTemplate.ImpulseChannel,
                ImpulseType = CinemachineImpulseDefinition.ImpulseTypes.Uniform,
                ImpulseShape = data.directionalPunchShape,
                ImpulseDuration = data.directionalPunchDuration,
                DissipationDistance = 1f
            };

            Vector3 punchDirection = baseVelocity.sqrMagnitude > 0f
                ? baseVelocity.normalized
                : Vector3.down;
            punchDirection.y += data.directionalPunchVerticalBias;
            punchDirection.z = 0f;
            if (punchDirection.sqrMagnitude <= Mathf.Epsilon)
                punchDirection = Vector3.down;
            else
                punchDirection.Normalize();

            definition.CreateEvent(
                source.transform.position,
                punchDirection * data.directionalPunchForce);
        }

        private static CinemachineImpulseDefinition CloneDefinition(CinemachineImpulseDefinition original)
        {
            return new CinemachineImpulseDefinition
            {
                ImpulseChannel = original.ImpulseChannel,
                ImpulseShape = original.ImpulseShape,
                CustomImpulseShape = original.CustomImpulseShape,
                ImpulseDuration = original.ImpulseDuration,
                ImpulseType = original.ImpulseType,
                DissipationRate = original.DissipationRate,
                RawSignal = original.RawSignal,
                AmplitudeGain = original.AmplitudeGain,
                FrequencyGain = original.FrequencyGain,
                RepeatMode = original.RepeatMode,
                Randomize = original.Randomize,
                TimeEnvelope = original.TimeEnvelope,
                ImpactRadius = original.ImpactRadius,
                DirectionMode = original.DirectionMode,
                DissipationMode = original.DissipationMode,
                DissipationDistance = original.DissipationDistance,
                PropagationSpeed = original.PropagationSpeed
            };
        }
    }
}
