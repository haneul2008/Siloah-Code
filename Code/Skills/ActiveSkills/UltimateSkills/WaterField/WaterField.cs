using Code.Contexts.Summons;
using Code.Effects;
using Code.Entities.StatSystem;
using Code.Modules;
using Code.Statuses;
using Code.Summons.Base;
using System.Collections.Generic;
using UnityEngine;
using Work.Common.Core.GondrLib.ObjectPool.RunTime;

namespace Assets.Code.Skills.ActiveSkills.UltimateSkills.WaterField
{
    public class WaterField : Summon<SkillSummonContext>
    {
#if UNITY_EDITOR
        [SerializeField] private List<ModuleOwner> testTargets;
#endif

        protected WaterFieldSkillDataSO _castedData;

        protected HashSet<ModuleOwner> _fieldTargets = new HashSet<ModuleOwner>();

        public override void SetUp(SkillSummonContext context)
        {
            base.SetUp(context);

            _castedData = context.SkillData as WaterFieldSkillDataSO;
            Debug.Assert(_castedData != null, "WaterFieldSkillDataSO is null");
        }

        public override void Release()
        {
            base.Release();

            List<ModuleOwner> targets = new List<ModuleOwner>(_fieldTargets);

            foreach (ModuleOwner target in targets)
                ExitTarget(target);

            Destroy(gameObject);
        }

        protected virtual void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out ModuleOwner moduleOwner))
                EnterTarget(moduleOwner);
        }

        protected virtual void OnTriggerExit(Collider other)
        {
            if (other.TryGetComponent(out ModuleOwner moduleOwner))
                ExitTarget(moduleOwner);
        }

        private void EnterTarget(ModuleOwner moduleOwner)
        {
            _fieldTargets.Add(moduleOwner);
            ApplyFieldEffects(moduleOwner);
            OnTargetEnter(moduleOwner);

#if UNITY_EDITOR
            testTargets.Add(moduleOwner);
#endif
        }

        private void ExitTarget(ModuleOwner moduleOwner)
        {
            _fieldTargets.Remove(moduleOwner);
            RemoveFieldEffects(moduleOwner);
            OnTargetExit(moduleOwner);

#if UNITY_EDITOR
            testTargets.Remove(moduleOwner);
#endif
        }

        protected virtual void OnTargetEnter(ModuleOwner target)
        {
        }

        protected virtual void OnTargetExit(ModuleOwner target)
        {
        }

        private void ApplyFieldEffects(ModuleOwner moduleOwner)
        {
            EntityStatCompo statCompo = moduleOwner.GetModule<EntityStatCompo>();

            if (statCompo is null || moduleOwner is IStatusHandler statusHandler == false) return;

            FieldEffects fieldEffects = _castedData.GetFieldEffects(moduleOwner, Owner);

            foreach (StatusFieldEffect statusEffect in fieldEffects.targetStatuses)
                statusHandler.ApplyStatus(statusEffect.payload);

            foreach (StatPair statPair in fieldEffects.targetStats)
            {
                if (statPair.isMultiplier)
                    statCompo.AddPercentModifier(statPair.stat, this, statPair.value);
                else
                    statCompo.AddModifier(statPair.stat, this, statPair.value);
            }
        }

        private void RemoveFieldEffects(ModuleOwner moduleOwner)
        {
            EntityStatCompo statCompo = moduleOwner.GetModule<EntityStatCompo>();

            if (statCompo is null || moduleOwner is IStatusHandler statusHandler == false) return;

            FieldEffects fieldEffects = _castedData.GetFieldEffects(moduleOwner, Owner);

            foreach (StatusFieldEffect statusEffect in fieldEffects.targetStatuses)
            {
                if (statusEffect.exitPolicy == FieldExitPolicy.RemoveStatus)
                    statusHandler.RemoveStatus(statusEffect.payload.statusType);
            }

            foreach (StatPair statPair in fieldEffects.targetStats)
            {
                statCompo.RemoveModifier(statPair.stat, this);
            }
        }
    }
}