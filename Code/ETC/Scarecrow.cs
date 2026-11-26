using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Dialogue;
using Code.Interactable.Destructibles;
using EventSystem;
using UnityEngine;
using UnityEngine.Events;

namespace Code.ETC
{
    public class Scarecrow : Destructible
    {
        [SerializeField] private GameEventChannelSO feedbackChannel;
        [SerializeField] private GameEventChannelSO dialogueChannel;
        [SerializeField] private AttackDataSO maxSkillAttackData;
        [SerializeField] private AttackDataSO secondSkillAttackData;
        [SerializeField] private Transform visualTrm;
        
        [SerializeField] private SpeechPrintHandler firstSuccess;
        [SerializeField] private SpeechPrintHandler secondSuccess;
        
        [SerializeField, Min(0f)] private float swayAngle = 10f;
        [SerializeField, Min(0f)] private float swaySpeed = 2f;
        [SerializeField] private SpeechPositionData[] positionDatas;
        
        [SerializeField] private string secondFailSpeechID;
        [SerializeField] private string firstSuccessSpeechID;
        [SerializeField] private string secondSuccessSpeechID;
        
        private Quaternion _initialLocalRotation;
        private float _swayTime;

        public bool IsSeemDialogue { get; set; }

        protected override void Awake()
        {
            base.Awake();

            if (visualTrm != null)
                _initialLocalRotation = visualTrm.localRotation;
        }

        private void Update()
        {
            if (visualTrm == null) return;

            _swayTime += Time.deltaTime * swaySpeed;
            float angle = Mathf.Sin(_swayTime) * swayAngle;
            visualTrm.localRotation = _initialLocalRotation * Quaternion.Euler(0f, 0f, angle);
        }

        public override bool TakeDamage(IDamageContext context)
        {
            if (context.AttackData == maxSkillAttackData)
            {
                context.BaseDamage = 999;
            }
            else
            {
                context.BaseDamage = 0;
                if (IsSeemDialogue && context.AttackData == secondSkillAttackData)
                {
                    dialogueChannel.RaiseEvent(
                        DialogueEvents.SpeechStartRequestEvent.Initializer(secondFailSpeechID, positionDatas));
                }
            }
            
            DamageText(context);

            return _healthModule?.TakeDamage(context) ?? false;
        }

        public void HandleOpenDoor()
        {
            if (IsSeemDialogue)
                secondSuccess.OnSpeechPrint();
            else
                firstSuccess.OnSpeechPrint();
        }

        private void DamageText(IDamageContext context)
        {
            GameEvent evt = FeedbackEvents.DamageTextFeedbackEvent.Initializer(
                context.BaseDamage,
                transform.position,
                context.IsCritical,
                context.AttackData?.attackType == AttackType.Power,
                IsDead, 
                context is IDamageTextContext damageTextContext ? damageTextContext.ForceColor : default);

            feedbackChannel.RaiseEvent(evt);
        }
    }
}
