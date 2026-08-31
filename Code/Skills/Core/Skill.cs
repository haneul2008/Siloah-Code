using System;
using System.Linq;
using Code.Combat;
using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Contexts.Summons;
using Code.Entities;
using Code.Modules;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Skills.Core
{
    public abstract class Skill : MonoBehaviour, ISkillLogic, IAttackSource, IEquippable
    {
        public UnityEvent OnCoolDownCompleteEvent;

        public UnityEvent OnCoolDownStartEvent;

        //상속 받은 스킬에서 스킬 지속 시간 끝날 때 OnSkillEndEvent 호출해주세요.
        public UnityEvent<Skill> OnSkillEndEvent;
        public UnityEvent OnSkillStartEvent;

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
            _damageModule = owner.GetModule<DamageModule>();
            OnSkillEndEvent.AddListener(SkillEndHandle);

            transform.SetParent(owner.transform, false);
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

        public virtual bool CanUseSkill(out SkillUseFailType type)
        {
            type = SkillUseFailType.NONE;
            
            if (_isUsing)
                type |= SkillUseFailType.IN_USE;
            else if (IsCoolDown)
                type |= SkillUseFailType.COOLDOWN;

            foreach (var req in SkillData.requirements)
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

            //비용 소비
            foreach (var consume in SkillData.costConsumptions)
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
                out isCritical, isSelfKnockback, knockbackDir);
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

    public abstract class Skill<T> : Skill where T : ActiveSkillDataSO
    {
        protected T _castedData;

        public override void InitializeSkill(ModuleOwner owner, SkillDataSO skillData)
        {
            base.InitializeSkill(owner, skillData);

            _castedData = SkillData as T;
            Debug.Assert(_castedData != null, $"Casted data is null : {SkillData}");
        }
    }
}