using Code.Contexts.Combats;
using Code.Contexts.Summons;
using Code.Detectors.Datas;
using Code.Entities.FSM;
using Code.Entities.Modules;
using Code.Modules;
using Code.Players.AttackSystem;
using Code.Players.Modules;
using Code.Players.States;
using Code.Skills.Core;
using Code.Utility;
using Code.Utility.Properties;
using Unity.VisualScripting;
using UnityEngine;

namespace Code.Skills.ActiveSkills.DefaultSouls.DarknessSkills.ShadowSpawnSkills
{
    public class ShadowSpawnSkill : Skill<ShadowSpawnSkillDataSO>
    {
        //나중에 리팩토링
        private PlayerAttackComponent _attackCompo;
        private EntityAnimator _animator;
        private ShadowAttacker _shadow;

        public override void InitializeSkill(ModuleOwner owner, SkillDataSO skillData)
        {
            base.InitializeSkill(owner, skillData);

            _attackCompo = owner.GetModule<PlayerAttackComponent>();
            _animator = owner.GetModule<EntityAnimator>();
        }

        protected override void ExecuteSkill()
        {
            GameObject instance = Instantiate(_castedData.shadowPrefab);
            _shadow = instance.GetComponent<ShadowAttacker>();

            SkillSummonContext context = GetSummonContext(transform.position, Vector3.zero, null);
            _shadow.SetUp(context);
            
            DoEndSkill(_castedData.spawnDuration, Release);
            
            _attackCompo.OnAttackStartEvent.AddListener(HandleAttackStartEvent);
            _attackCompo.OnAttackEvent.AddListener(HandleAttackEvent);
            _animator.OnAnimationPlay += HandleAnimPlay;
        }

        public override void UnEquip(ModuleOwner target)
        {
            base.UnEquip(target);
            
            Release();
        }

        private void Release()
        {
            _attackCompo.OnAttackStartEvent.RemoveListener(HandleAttackStartEvent);
            _attackCompo.OnAttackEvent.RemoveListener(HandleAttackEvent);
            _animator.OnAnimationPlay -= HandleAnimPlay;
            
            _shadow?.Release();
            _shadow = null;
        }

        public override void UpdateSkill()
        {
            base.UpdateSkill();
            
            RecordInfo();
        }

        private void HandleAnimPlay(PropertyDataSO param, object value)
        {
            if(_castedData.recordTargetAnims.Contains(param) == false) return;
            
            RecordInfo(param, value);
        }

        private void HandleAttackStartEvent() => RecordInfo(null, null, true);

        private void HandleAttackEvent()
        {
            AttackActionDataSO actionData = _attackCompo.CurrentActionData;
            DamageContext dmgContext = CalculateDamage(actionData.attackData, _shadow, out _);
            RecordInfo(null, null, false, true, actionData.casterData, dmgContext);
        }

        private void RecordInfo(PropertyDataSO param = null, object value = null, bool isAttackStart = false,
            bool castDamage = false, DetectorDataSO casterData = null, DamageContext context = null)
        {
            float facingDir = EntityUtility.GetFacingDirection(_entity).x;
            
            _shadow?.RecordInfo(new EntityAction(transform.position, transform.rotation, facingDir, param, 
                value, isAttackStart, castDamage, casterData, context, Time.time));
        }
    }
}