using Assets.Code.Enemies.Core.Attack.AttackerData.Special.PurpleCrystalGolem;
using Code.Combat;
using Code.Detectors.Datas;
using Code.Enemies.Core;
using Code.Enemies.Core.Attack.Attacker;
using Code.Enemies.Core.Attack.AttackerData;
using Code.Enemies.Summon.Jewels;
using Code.Entities.StatSystem;
using EventSystem;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Code.Enemies.Core.Attack.Attacker.Special.PurpleCrystalGolem
{
    public class CrystalLaserAttacker : AbstractAttacker
    {
        [SerializeField] private Transform settingTrm;
        [SerializeField] private Transform fireTrm;
        [SerializeField] private PurpleBeam beam;

        private CrystalLaserAttackerDataSO _attackerData;

        public override void Initialize(DamageModule damageModule, Enemy enemy, StatSO damageStat, GameEventChannelSO feedbackChannel)
        {
            base.Initialize(damageModule, enemy, damageStat, feedbackChannel);

            beam.gameObject.SetActive(false);
            beam.Source = _enemy;
        }

        public override void SetupAttacker(AbstractAttackerDataSO attackerData)
        {
            base.SetupAttacker(attackerData);

            _attackerData = attackerData as CrystalLaserAttackerDataSO;
            Debug.Assert(_attackerData != null, $"AttackerData is not CrystalLaserAttackerData");
        }

        public override void StartAttack()
        {
            beam.transform.position = settingTrm.position;
            beam.SetUp(new List<DetectorDataSO>() { _attackerData.casterData }, _attackerData.attackData);
            beam.gameObject.SetActive(true);

            PlayEffect(_attackerData);
        }

        public override void AttackTriggered()
        {
            beam.transform.position = fireTrm.position;
            beam.HandleStartAttack(false);

            Impulse(_attackerData);
        }

        public override void EndAttack()
        {
            beam.HandleEndAttack(false);
            beam.gameObject.SetActive(false);
        }
    }
}
