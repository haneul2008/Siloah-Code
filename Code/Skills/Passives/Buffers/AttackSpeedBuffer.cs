using System;
using Code.Entities.StatSystem;
using Code.Modules;
using UnityEngine;

namespace Code.Skills.Passives.Buffers
{
    [Serializable]
    public class AttackSpeedBuffer : Buffer
    {
        [SerializeField] private float speedModifier;
        [SerializeField] private StatSO attackSpeedStat;
        
        private EntityStatCompo _statCompo;
        private float _prevSpeed;
        
        public override void Initialize(ModuleOwner owner)
        {
            base.Initialize(owner);
            
            _statCompo = owner.GetModule<EntityStatCompo>();
            Debug.Assert(_statCompo != null, $"Stat compo is null : {owner}");
        }

        public override void Enhance(float enhancementMultiplier)
        {
            _prevSpeed = speedModifier;
            speedModifier *= enhancementMultiplier;
            _statCompo.AddModifier(attackSpeedStat, this, speedModifier);
        }

        public override void Rollback()
        {
            speedModifier = _prevSpeed;
            _statCompo.RemoveModifier(attackSpeedStat, this);
        }
    }
}