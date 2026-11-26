using System.Collections;
using Code.Combat.Attacks;
using Code.Combat.KnockBacks;
using Code.Contexts.Combats;
using Code.Entities.FSM;
using Code.Interactable;
using Code.Players;
using Code.Souls.Core;
using DG.Tweening;
using Input;
using UnityEngine;

namespace Code.Vehicles
{
    public class Vehicle : StateMachineUseEntity, IInteractable, IAttackSource, IAttackable
    {
        [field: SerializeField] public PlayerInputSO PlayerInput { get; private set; }
        [SerializeField] private Transform ridingPointTrm;
        public Transform AttackerTrm => transform;
        public Transform Transform => transform;
        public IAttackSource Source => _player;
        [field: SerializeField] public int Energy { get; private set; } = 15;
        [field: SerializeField] public float InteractionUIOffsetYPos { get; private set; } = 1f;

        [SerializeField] private float disableDelayTime = 7.0f;
        
        private Player _player;

        protected override void HandleHitEvent(IDamageContext context, int finalDamage)
        {
            base.HandleHitEvent(context, finalDamage);
            AddEnergy(-1);
        }

        protected override void HandleStopBound()
        { }

        public override void KnockBack(KnockBackDataSO knockBackData, float xDirection, float knockbackMultiplier)
        { }

        public override bool CheckIsAirborne() => false;
        public override SoulType GetSoulType() => SoulType.NONE;

        protected override void Start()
        {
            ChangeState("WAIT");
        }

        public void Select(bool isSelect)
        { }

        public void Interact(Transform owner)
        {
            if (owner.TryGetComponent(out Player player))
            {
                StartCoroutine(WaitCoroutine(player));
            }
        }
        
        IEnumerator WaitCoroutine(Player player)
        {
            yield return new WaitForSeconds(0.5f);
            
            _player = player;
            player.transform.SetParent(ridingPointTrm);
            player.transform.localPosition = Vector3.zero;
            
            player.ChangeState("RIDING");
            ChangeState("IDLE");
        }

        public void AddEnergy(int amount)
        {
            Energy += amount;

            if (Energy <= 0)
            {
                _player.transform.SetParent(null); 
                _player.ChangeState("IDLE");
                ChangeState("RUN_AWAY");
                DOVirtual.DelayedCall(disableDelayTime, () => gameObject.SetActive(false));
            }
        }
    }
}