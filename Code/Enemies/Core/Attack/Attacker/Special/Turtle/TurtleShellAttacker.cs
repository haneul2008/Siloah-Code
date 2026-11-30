using DependencyInjection.Runtime;
using System;
using Assets.Code.Enemies.Core.Attack.AttackerData.Special.Turtle;
using Assets.Code.Enemies.Core.BossSystem.Bosses;
using Code.Combat;
using Code.Contexts.Combats;
using Code.Detectors;
using Code.Detectors.Datas;
using Code.Enemies.Core;
using Code.Enemies.Core.Attack.Attacker;
using Code.Enemies.Core.Attack.AttackerData;
using Code.Entities.Modules;
using Code.Entities.StatSystem;
using EventSystem;
using UnityEngine;

namespace Assets.Code.Enemies.Core.Attack.Attacker.Special.Turtles
{
    public class TurtleShellAttacker : AbstractAttacker
    {
        [Inject] private DetectorManager _detectorManager;

        [SerializeField] private DamageCaster damageCaster;
        [SerializeField] private Collider shellCollider;

        private TurtleShellAttackerDataSO _attackerData;
        private DetectorDataSO _detectorData;

        public override void Initialize(DamageModule damageModule, Enemy enemy, StatSO damageStat, GameEventChannelSO feedbackChannel)
        {
            base.Initialize(damageModule, enemy, damageStat, feedbackChannel);

            shellCollider.enabled = false;
        }

        public override void SetupAttacker(AbstractAttackerDataSO attackerData)
        {
            base.SetupAttacker(attackerData);

            _attackerData = attackerData as TurtleShellAttackerDataSO;
            Debug.Assert(_attackerData != null, $"Attacker data is not Turtle shell attacker");

            _detectorData = _attackerData.detectorData.Clone() as DetectorDataSO;
            _detectorManager.SetDetectorData(_detectorData);
        }

        public override void AttackTriggered()
        {
        }

        public override void StartAttack() => shellCollider.enabled = true;

        public override void EndAttack() => shellCollider.enabled = false;

        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject != _enemy.gameObject && IsAnotherTurtle(other))
            {
                _detectorData.detectLayerMask = _attackerData.turtleLayer;
                CastDamage();
            }
            else
            {
                _detectorData.detectLayerMask = _attackerData.targetLayer;
                CastDamage();
            }
        }

        //만약 충돌한애가 거북이라면 떨어지는 상태인지 체크
        private bool IsAnotherTurtle(Collider other)
        {
            if (other.TryGetComponent(out Turtle turtle) == false) return false;

            EntityMovement movement = turtle.GetModule<EntityMovement>();

            if (movement.IsGrounded || movement.VerticalVelocity >= 0) return false;
            
            return true;
        }

        private void CastDamage()
        {
            DamageContext dmgContext = _damageModule.GetDamageContext(
                _damageStat, _attackerData.attackData, _enemy, _enemy, out _);

            damageCaster.StartCasting();
            damageCaster.CastDamage(_detectorData, dmgContext, out _);
        }
    }
}