using System;
using System.Collections.Generic;
using System.Linq;
using Code.Combat;
using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Contexts.Summons;
using Code.Entities;
using Code.Modules;
using DependencyInjection.Runtime;
using DependencyInjection.Runtime.Extensions;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Skills.Core
{
    public abstract class Skill : MonoBehaviour, ISkillLogic, IAttackSource, IEquippable, ICooldownable
    {
        private Injector _ruleInjector;
        private ISkillAction[] _costs;
        private ISkillCondition[] _requirements;

        public IAttackSource Source { get; private set; }

        public UnityEvent<Skill> OnSkillEndEvent;
        public UnityEvent OnSkillStartEvent;
        public event Action OnCoolDownCompleteEvent;
        public event Action OnCoolDownStartEvent;

        public ActiveSkillDataSO SkillData { get; private set; }

        [Header("테스트하려고 직렬화함")] [SerializeField]
        protected Entity _entity;

        public float Cooldown => SkillData.cooldown;
        public float CooldownTimer => _cooldownTimer;
        public bool IsCoolDown => _cooldownTimer > 0;
        public bool IsUsing => _isUsing;

        protected DamageModule _damageModule;
        protected Tween _endTween;
        protected float _cooldownTimer;
        protected bool _isUsing;

        public virtual void InitializeSkill(ModuleOwner owner, SkillDataSO skillData)
        {
            _entity = owner as Entity;
            SkillData = skillData as ActiveSkillDataSO;
            SetSkillRules();
            _damageModule = owner.GetModule<DamageModule>();
            OnSkillEndEvent.AddListener(SkillEndHandle);

            transform.SetParent(owner.transform, false);

            if (_entity is IAttackSource source) Source = source;
        }

        protected virtual void OnDestroy()
        {
            _endTween?.Kill();
            OnSkillEndEvent.RemoveListener(SkillEndHandle);
        }

        protected virtual void SkillEndHandle(Skill skill)
        {
            _isUsing = false;
            _cooldownTimer = Cooldown;
            OnCoolDownStartEvent?.Invoke();
        }

        private void Update()
        {
            if (_isUsing || _cooldownTimer <= 0) return;

            _cooldownTimer -= Time.deltaTime;

            if (_cooldownTimer <= 0)
            {
                _cooldownTimer = 0;
                OnCoolDownCompleteEvent?.Invoke();
            }
        }

        public virtual void UpdateSkill()
        {
        }

        internal void ConfigureRuleInjection(ActiveSkillDataSO data, Injector injector)
        {
            bool hasInjectableRules = data.costConsumptions?.Any(Injector.HasInjectableMembers) == true ||
                data.requirements?.Any(Injector.HasInjectableMembers) == true;
            _ruleInjector = hasInjectableRules ? injector : null;
        }

        protected void SetSkillRules(IEnumerable<ISkillAction> extraCosts = null,
            IEnumerable<ISkillCondition> extraRequirements = null, Injector extraRuleInjector = null)
        {
            Injector ruleInjector = extraRuleInjector ?? _ruleInjector;
            _costs = (SkillData.costConsumptions ?? Enumerable.Empty<ISkillAction>()).Concat(extraCosts ?? Array.Empty<ISkillAction>())
                .Select(rule => CreateRuntimeRule(rule, ruleInjector)).ToArray();
            _requirements = (SkillData.requirements ?? Enumerable.Empty<ISkillCondition>()).Concat(extraRequirements ?? Array.Empty<ISkillCondition>())
                .Select(rule => CreateRuntimeRule(rule, ruleInjector)).ToArray();
        }

        private static T CreateRuntimeRule<T>(T rule, Injector injector) where T : class
        {
            T runtimeRule = rule is ICloneable cloneable ? (T)cloneable.Clone() : rule;
            if (!Injector.HasInjectableMembers(runtimeRule)) return runtimeRule;

            if (injector == null)
                throw new InvalidOperationException($"An Injector is required for the skill rule {runtimeRule.GetType().Name}.");

            return injector.CreateAndInject(runtimeRule);
        }

        public virtual bool CanUseSkill(out SkillUseFailType type)
        {
            type = SkillUseFailType.NONE;

            if (_isUsing)
                type |= SkillUseFailType.IN_USE;
            else if (IsCoolDown)
                type |= SkillUseFailType.COOLDOWN;

            foreach (var req in _requirements)
            {
                req.CanExecute(_entity, SkillData, out SkillUseFailType failType);
                type |= failType;
            }

            return type == SkillUseFailType.NONE;
        }

        public virtual bool UseSkill()
        {
            if (!CanUseSkill(out _)) return false;

            _isUsing = true;

            foreach (var consume in _costs)
                consume.Execute(_entity, SkillData);

            OnSkillStartEvent?.Invoke();

            ExecuteSkill();

            return true;
        }

        protected abstract void ExecuteSkill();

        public virtual void CancelSkill()
        {
            _isUsing = false;
            _cooldownTimer = 0;
            _endTween?.Kill();
            _endTween = null;
        }

        public virtual void EndImmediately()
        {
            if (_endTween != null && _endTween.IsActive())
                _endTween.Complete(true);
            else
                OnSkillEndEvent?.Invoke(this);
        }

        protected virtual DamageContext CalculateDamage(AttackDataSO attackData, IAttackable attacker,
            out bool isCritical, bool isSelfKnockback = false, float knockbackDir = 0f)
        {
            isCritical = false;
            return _damageModule?.GetDamageContext(SkillData.majorDamageStat, attackData, this, attacker,
                out isCritical, isSelfKnockback, knockbackDir, SkillData.attackerSoulType, SkillData.signatureColor);
        }

        protected virtual SkillSummonContext GetSummonContext(Vector3 pos, Vector3 rot, DamageContext dmgContext)
        {
            return new SkillSummonContext(_entity, pos, rot, this, SkillData, dmgContext);
        }

        protected virtual void DoEndSkill(float duration, Action onComplete = null)
        {
            _endTween = DOVirtual.DelayedCall(duration, () =>
            {
                OnSkillEndEvent?.Invoke(this);
                onComplete?.Invoke();
                _endTween = null;
            }, false);
        }

        public virtual void Equip(ModuleOwner target)
        {

        }

        public virtual void UnEquip(ModuleOwner target)
        {
            _endTween?.Kill();
            _endTween = null;

            if(_isUsing)
                OnSkillEndEvent?.Invoke(this);
        }
    }
}
