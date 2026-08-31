using System;
using System.Collections.Generic;
using Code.Combat;
using Code.Contexts.Combats;
using Code.Modules;
using Code.Players.Modules;
using Code.Skills.Core;
using Code.Skills.Passives.Base;
using UnityEngine;
using UnityEngine.Serialization;
using Buffer = Code.Skills.Passives.Buffers.Buffer;

namespace Code.Skills.Passives.Impl
{
    [Serializable]
    public class SkillBuffPassive : EnhanceablePassiveLogic, ICloneable
    {
        [SerializeField] private List<SkillKeyType> targetSkillKeys;
        [SerializeField] private float duration;
        [SerializeReference, SubclassSelector] private Buffer buffer;

        private PlayerSkillManagement _skillManagement;

        private bool _isBuffActive;
        private float _lastSkillTime;
        private float _prevBufferAmount;
        private float _buffMultiplier = 1;

        public override void InitializeSkill(ModuleOwner owner, SkillDataSO skillData)
        {
            base.InitializeSkill(owner, skillData);

            buffer.Initialize(owner);
            
            _skillManagement = owner.GetModule<PlayerSkillManagement>();
        }

        public override void Equip(ModuleOwner _)
        {
            foreach (SkillKeyType keyType in targetSkillKeys)
            {
                Skill skill = _skillManagement.GetEquipSkill<Skill>(keyType);
                skill.OnSkillStartEvent.AddListener(HandleSkillStart);
            }
        }

        public override void UnEquip(ModuleOwner _)
        {
            foreach (SkillKeyType keyType in targetSkillKeys)
            {
                Skill skill = _skillManagement.GetEquipSkill<Skill>(keyType);
                skill.OnSkillStartEvent.RemoveListener(HandleSkillStart);
            }
        }

        public override void UpdateSkill()
        {
            base.UpdateSkill();
            
            if(_isBuffActive == false || Time.time - _lastSkillTime < duration ) return;

            _isBuffActive = false;
            buffer?.Rollback();
        }

        private void HandleSkillStart()
        {
            if(_isBuffActive) return;
            
            buffer?.Enhance(_buffMultiplier);
            _lastSkillTime = Time.time;
            _isBuffActive = true;
        }
        
        public object Clone() => MemberwiseClone();
        
        public override void Enhance(float enhancementMultiplier)
        {
            _prevBufferAmount = enhancementMultiplier;
            _buffMultiplier *= enhancementMultiplier;
        }

        public override void Rollback()
        {
            _buffMultiplier = _prevBufferAmount;
        }
    }
}