using DependencyInjection.Runtime;
using Ami.BroAudio;
using Code.Contexts.Summons;
using Code.Enemies.Core.Attack.AttackerData;
using Code.Enemies.Core.Attack.AttackerData.Special.Jeweler;
using Code.Enemies.Summon;
using UnityEngine;
using Work.Common.Core.GondrLib.ObjectPool.RunTime;
using Random = UnityEngine.Random;

namespace Code.Enemies.Core.Attack.Attacker.Special.Jeweler
{
    public class JewelerRushAttacker : CollisionAttacker
    {
        [Inject] private PoolManagerMono _poolManager;

        private float _throwTimer;
        private JewelerRushAttackerDataSO _jewelerAttackerData;

        private const float ThrowTime = 0.75f; 
        
        public override void SetupAttacker(AbstractAttackerDataSO attackerData)
        {
            base.SetupAttacker(attackerData);
            _jewelerAttackerData = attackerData as JewelerRushAttackerDataSO;
            
            Debug.Assert(_jewelerAttackerData != null, "AttackerData is not CastAttackerData");
        }

        public override void AttackTriggered()
        {
            base.AttackTriggered();
            _throwTimer = ThrowTime;
        }

        protected override void Update()
        {
            base.Update();

            if (_isCasting == false) return;
            
            _throwTimer += Time.deltaTime;

            if (_throwTimer >= ThrowTime)
            {
                _throwTimer = 0f;
                ThrowRandomJewel(Random.value < _jewelerAttackerData.redJewelPercent);
                
                if (_jewelerAttackerData.soundId.IsValid())
                    BroAudio.Play(_jewelerAttackerData.soundId); 
            }
        }

        private void ThrowRandomJewel(bool isRedJewel)
        {
            Vector3 offset = _jewelerAttackerData.summonPos;
            offset.x = _renderer.IsFacingRight ? offset.x : -offset.x;
            
            Vector3 summonPos = _enemy.transform.position + offset;
            
            EnemySummon summon = _poolManager.Pop<EnemySummon>(isRedJewel ? _jewelerAttackerData.redJewelItem : _jewelerAttackerData.greenJewelItem);
            SummonContext context = new SummonContext(_enemy, summonPos, Vector3.zero);
            summon.SetUp(context);
            summon.SetEnemySummon(_enemy, _damageModule, _damageStat, isRedJewel ? _jewelerAttackerData.redJewelSummonData : _jewelerAttackerData.greenJewelSummonData);
        }
    }
}