using DependencyInjection.Runtime.Extensions;
using DependencyInjection.Runtime;
using Code.Combat;
using Code.Contexts.Combats;
using Code.Contexts.Summons;
using Code.Detectors.Datas;
using Code.Entities.Modules;
using Code.Modules;
using Code.Players.AttackSystem.Data;
using Code.Skills.Core;
using Code.Utility;
using Code.Utility.Properties;
using DG.Tweening;
using UnityEngine;

namespace Code.Skills.ActiveSkills.DefaultSouls.DarknessSkills.ShadowSpawnSkills
{
    public class ShadowSpawnSkill : ActiveSkill<ShadowSpawnSkillDataSO>
    {
        [Inject] private Injector _injector;

        [Inject] private ComboManager _comboManager;

        private ComboAttackComponent _attackCompo;
        private EntityAnimator _animator;
        private HealthModule _health;
        private ShadowAttacker _shadow;
        private bool _isInvincible;
        private float _startTime;

        public override void InitializeSkill(ModuleOwner owner, SkillDataSO skillData)
        {
            base.InitializeSkill(owner, skillData);

            _attackCompo = owner.GetModule<ComboAttackComponent>();
            _animator = owner.GetModule<EntityAnimator>();
            _health = owner.GetModule<HealthModule>();
        }

        protected override void ExecuteSkill()
        {
            GameObject instance = _injector.Instantiate(_castedData.shadowPrefab);
            _shadow = instance.GetComponent<ShadowAttacker>();

            SkillSummonContext context = GetSummonContext(transform.position, Vector3.zero, null);
            _shadow.SetUp(context);

            _attackCompo.OnAttackStartEvent.AddListener(HandleAttackStartEvent);
            _attackCompo.OnAttackEvent.AddListener(HandleAttackEvent);
            _animator.OnAnimationPlay += HandleAnimPlay;

            _comboManager.OnComboCountResetEvent += HandleComboCountReset;
            _health.OnHitEvent.AddListener(HandleOwnerHit);

            _startTime = Time.time;
        }

        public override void UnEquip(ModuleOwner target)
        {
            base.UnEquip(target);

            Release(true);
        }

        public override void Switch(bool isActive)
        {
            if (isActive) return;
            if (IsUsing == false && _shadow == null) return;

            _endTween?.Kill();
            _endTween = null;

            if (IsUsing)
                OnSkillEndEvent?.Invoke(this);

            Release(true);
        }

        private bool Release(bool force)
        {
            if (_isInvincible && force == false) return false;

            _attackCompo.OnAttackStartEvent.RemoveListener(HandleAttackStartEvent);
            _attackCompo.OnAttackEvent.RemoveListener(HandleAttackEvent);
            _animator.OnAnimationPlay -= HandleAnimPlay;

            _shadow?.Release();
            _shadow = null;

            _comboManager.OnComboCountResetEvent -= HandleComboCountReset;
            _health.OnHitEvent.RemoveListener(HandleOwnerHit);
            
            return true;
        }

        private void HandleOwnerHit(IDamageContext _, int dmg)
        {
            if(Time.time < _startTime + _castedData.ignoreTime) return;

            if(Release(false))
                DoEndSkill(0f);
        }

        private void HandleComboCountReset(ComboResetType resetType)
        {
            if (resetType != ComboResetType.Time || Time.time < _startTime + _castedData.ignoreTime) return;

            if(Release(false))
                DoEndSkill(0f);
        }

        public override void UpdateSkill()
        {
            base.UpdateSkill();
            
            RecordInfo();
        }

        private void HandleAnimPlay(PropertyDataSO param, object value)
        {
            if (_castedData.recordTargetAnims.Contains(param) == false) return;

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

        public void SetShadowInvincible(bool isInvincible)
        {
            _isInvincible = isInvincible;

            if (isInvincible)
                _endTween?.Pause();
            else
                _endTween?.Play();
        }
    }
}
