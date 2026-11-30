using DependencyInjection.Runtime;
using Code.Combat;
using Code.Combat.Attacks;
using Code.Combat.KnockBacks;
using Code.Contexts.Combats;
using Code.Effects;
using Code.Entities.StatSystem;
using Code.Feedbacks;
using Code.Modules;
using Code.Skills.Core;
using Code.Utility;
using EventSystem;
using GondrLib.ObjectPool.RunTime;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Work.Common.Core.GondrLib.ObjectPool.RunTime;

namespace Code.Skills.Passives.Impl
{
    public struct ComboState
    {
        public int comboCount;
        public float lastAttackTime;

        public ComboState(int comboCount, float lastAttackTime)
        {
            this.comboCount = comboCount;
            this.lastAttackTime = lastAttackTime;
        }

        public void AddComboCount()
        {
            comboCount++;
            lastAttackTime = Time.time;
        }
    }

    [Serializable]
    public class LightPassive : DamageContextModifyPassive, IAttackable
    {
        [Inject] private PoolManagerMono _poolManager;

        public Transform AttackerTrm => _owner.transform;

        [SerializeField] private List<AttackDataSO> burstTargets;
        [SerializeField] private AttackDataSO burstAttackData;
        [SerializeField] private PoolItemSO effectItem;
        [SerializeField] private StatSO burstHitCountStat;
        [SerializeField] private GameEventChannelSO combatChannel;
        [SerializeField] private float comboKeepDuration;
        [SerializeField] private string feedbackName;

        private IAttackSource _ownerSource;
        private HealthModule _ownerHealth;
        private FeedbackModule _ownerFeedbackModule;

        private StatSO _burstHitCount;
        private Dictionary<IDamageable, ComboState> _comboStatePairs = new Dictionary<IDamageable, ComboState>();
        private List<IDamageable> _deleteTargets = new List<IDamageable>();

        public override void InitializeSkill(ModuleOwner owner, SkillDataSO skillData)
        {
            base.InitializeSkill(owner, skillData);

            _ownerSource = owner as IAttackSource;
            Debug.Assert(_ownerSource != null, $"Owner is not attack source");

            _ownerHealth = owner.GetModule<HealthModule>();
            _ownerFeedbackModule = owner.GetModule<FeedbackModule>();

            EntityStatCompo statCompo = owner.GetModule<EntityStatCompo>();
            _burstHitCount = statCompo.GetStat(burstHitCountStat) ?? burstHitCountStat;
        }

        protected override void OnActivate(ModuleOwner target)
        {
            base.OnActivate(target);

            _ownerHealth.OnHitEvent.AddListener(HandleHit);
            combatChannel.AddListener<AttackSuccessEvent>(HandleAttackSuccess);
        }

        protected override void OnDeactivate(ModuleOwner target)
        {
            base.OnDeactivate(target);

            _ownerHealth.OnHitEvent.RemoveListener(HandleHit);

            _comboStatePairs.Clear();
            combatChannel.RemoveListener<AttackSuccessEvent>(HandleAttackSuccess);
        }

        public override void UpdateSkill()
        {
            base.UpdateSkill();
            CheckComboTimeLimited();
        }

        private void CheckComboTimeLimited()
        {
            foreach (KeyValuePair<IDamageable, ComboState> kvp in _comboStatePairs)
            {
                if (Time.time > kvp.Value.lastAttackTime + comboKeepDuration)
                    _deleteTargets.Add(kvp.Key);
            }

            foreach (IDamageable target in _deleteTargets)
                _comboStatePairs.Remove(target);

            _deleteTargets.Clear();
        }

        private void HandleAttackSuccess(AttackSuccessEvent evt)
        {
            if (evt.dmgContext is not DamageContext context || context.Source != _ownerSource) return;
            if (IsEmptyTargetAttacks() == false && burstTargets.Contains(evt.dmgContext.AttackData) == false) return;

            foreach (IDamageable damageable in evt.damageables)
            {
                if (AddComboCount(damageable) == false) return;

                if (_comboStatePairs[damageable].comboCount >= Mathf.RoundToInt(_burstHitCount.Value))
                {
                    _comboStatePairs.Remove(damageable);

                    context.ForceColor = _passiveData.signatureColor;
                    context.ReplaceAttackData(burstAttackData);

                    if (damageable.TakeDamage(context))
                    {
                        Knockback(damageable, context.KnockbackMultiplier);
                        PlayEffect(damageable);
                    }
                }
            }
        }

        private bool AddComboCount(IDamageable damageable)
        {
            if (_comboStatePairs.ContainsKey(damageable) == false)
                _comboStatePairs.Add(damageable, new ComboState(0, Time.time));

            if(_comboStatePairs.TryGetValue(damageable, out ComboState comboState))
            {
                comboState.AddComboCount();
                _comboStatePairs[damageable] = comboState;
            }

            return true;
        }

        private void HandleHit(IDamageContext context, int dmg) => _comboStatePairs.Clear();

        private void Knockback(IDamageable target, float knockbackMultiplier)
        {
            if(target is IKnockBackable knockBackable)
            {
                float xDir = EntityUtility.GetFacingDirection(_owner).x;
                knockBackable.KnockBack(burstAttackData.knockBackData, xDir, knockbackMultiplier);
            }
        }

        private void PlayEffect(IDamageable target)
        {
            MonoBehaviour mono = target as MonoBehaviour;
            Debug.Assert(mono != null, $"Target is not MonoBehaviour");

            PoolingEffect effect = _poolManager.Pop<PoolingEffect>(effectItem);
            effect.PlayVFX(mono.transform.position, Quaternion.identity, mono.transform);

            _ownerFeedbackModule.PlayFeedback(feedbackName);
        }

        public void AddBurstTarget(AttackDataSO attackData) => burstTargets.Add(attackData);
        public void RemoveBurstTarget(AttackDataSO attackData) => burstTargets.Remove(attackData);
    }
}
