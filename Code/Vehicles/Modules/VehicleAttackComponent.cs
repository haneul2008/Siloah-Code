using DependencyInjection.Runtime;
using System;
using Code.Combat;
using Code.Entities;
using Code.Players.AttackSystem;
using Code.Players.AttackSystem.Data;
using Code.Players.Modules;
using Code.Souls.Core;
using UnityEngine;

namespace Code.Vehicles.Modules
{
    public class VehicleAttackComponent : ComboAttackComponent
    {
        [Inject] private ComboManager _comboManager;

        [SerializeField] private EntityFinderSO playerFinder;
        [field: SerializeField] public AttackComboDataSO DefaultAttackCombo { get; private set; }

        private void Start()
        {
            ISoulTypeSettable soulTypeSettable = playerFinder.Target.GetModule<PlayerSoulManagement>();
            AttackHandlerInitialize(soulTypeSettable);
        }

        protected override void HandleAttackTrigger()
        {
            if (!CanProcessAttackTrigger) return;
            if (!TryGetAttackHandler(CurrentComboData, out _))
            {
                Debug.LogError($"Missing attack handler for {CurrentComboData}", this);
                return;
            }
            
            //실질적인 공격
            base.HandleAttackTrigger();

            if (!IsCurrentHitSuccess) return;

            _comboManager.AddCombo();
            OnAttackSuccessEvent?.Invoke();

            if (HasCurrentAttackKill)
                OnKillHitEvent?.Invoke();
            else if (IsCurrentAttackCritical)
                OnCriticalHitEvent?.Invoke();
            else if (IsCurrentAttackPower)
                OnPowerHitEvent?.Invoke();
            else if (IsCurrentAttackFinisher())
                OnComboFinisherHitEvent?.Invoke();
            else
                OnNormalHitEvent?.Invoke();
        }
    }
}
