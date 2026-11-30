using DependencyInjection.Runtime;
using Assets.Code.Summons.Traps;
using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Entities.Modules;
using Code.Modules;
using Code.Skills.Core;
using System;
using System.Collections.Generic;
using UnityEngine;
using Work.Common.Core.GondrLib.ObjectPool.RunTime;

namespace Assets.Code.Skills.ActiveSkills.WaterSouls.WaterTrapSkills
{
    public class WaterTrapSkill : ActiveSkill<WaterTrapSkillDataSO>
    {
        [Inject] private PoolManagerMono _poolManager;

        public event Action OnTrapCountChange;
        public int CurrentTrapCount { get; private set; }
        
        private Dictionary<WaterTrap, float> _activeTraps = new Dictionary<WaterTrap, float>();
        private EntityAnimator _animator;
        private EntityAnimatorTrigger _animTrigger;

        public override void InitializeSkill(ModuleOwner owner, SkillDataSO skillData)
        {
            base.InitializeSkill(owner, skillData);

            _animator = _entity.GetModule<EntityAnimator>();
            _animTrigger = _entity.GetModule<EntityAnimatorTrigger>();
        }

        public override bool CanUseSkill(out SkillUseFailType type)
        {
            return base.CanUseSkill(out type) && CurrentTrapCount < _castedData.maxTrapCount;
        }

        protected override void ExecuteSkill()
        {
            float trapSpeed = _castedData.trapSpeeds[CurrentTrapCount];

            _animator.SetParam(_castedData.trapSpeedParam, trapSpeed);

            _animTrigger.OnSkillAction += HandleSetTrap;
            _animTrigger.OnAnimationEndTrigger += HandleAnimationEnd;
        }

        private void HandleSetTrap()
        {
            WaterTrap trap = _poolManager.Pop<WaterTrap>(_castedData.trapItems[CurrentTrapCount]);

            CombatSummonContext context = new CombatSummonContext(_entity, transform.position, Vector3.zero, _entity as IAttackSource);

            trap.SetUp(context);
            trap.OnTrapped.AddListener(HandleTrapped);

            CurrentTrapCount++;
            _activeTraps.Add(trap, Time.time);
            
            OnTrapCountChange?.Invoke();
        }

        private void HandleAnimationEnd()
        {
            _animTrigger.OnSkillAction -= HandleSetTrap;
            _animTrigger.OnAnimationEndTrigger -= HandleAnimationEnd;

            OnSkillEndEvent?.Invoke(this);
        }

        private void HandleTrapped(Trap trap) => RemoveTrap((WaterTrap)trap);

        public override void UpdateSkill()
        {
            base.UpdateSkill();

            foreach (KeyValuePair<WaterTrap, float> kvp in _activeTraps)
            {
                if (Time.time < kvp.Value + _castedData.trapDuration) return;

                RemoveTrap(kvp.Key);
                kvp.Key.Release();

                break;
            }
        }

        private void RemoveTrap(WaterTrap trap)
        {
            _activeTraps.Remove(trap);

            trap.OnTrapped.RemoveListener(HandleTrapped);

            CurrentTrapCount--;
            OnTrapCountChange?.Invoke();
        }
    }
}
