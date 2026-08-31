using System;
using Code.Combat;
using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Effects;
using Code.Entities.Modules;
using Code.Entities.StatSystem;
using Code.Modules;
using Code.Skills.Core;
using GondrLib.ObjectPool.RunTime;
using Lofelt.NiceVibrations;
using UnityEngine;
using Work.Common.Core.GondrLib.ObjectPool.RunTime;

namespace Code.Skills.Passives.Impl
{
    [Serializable]
    public class LightPassive : DamageContextModifyPassive, IAttackable
    {
        public Transform AttackerTrm => _owner.transform;
        
        [SerializeField] private AttackDataSO burstAttackData;
        [SerializeField] private PoolItemSO effectItem;
        [SerializeField] private float burstCnt;

        private IAttackSource _attackSource;
        private EntityMovement _ownerMovement;
        
        private float _airComboCnt;
        private bool _isBurst;

        public override void InitializeSkill(ModuleOwner owner, SkillDataSO skillData)
        {
            base.InitializeSkill(owner, skillData);
            
            _attackSource = owner as IAttackSource;
            Debug.Assert(_attackSource != null, $"Owner is not attack source");
            
            _ownerMovement = owner.GetModule<EntityMovement>();
        }

        public override void Equip(ModuleOwner target)
        {
            base.Equip(target);

            _ownerMovement.OnLandedEvent.AddListener(HandleLanded);
        }

        public override void UnEquip(ModuleOwner target)
        {
            base.UnEquip(target);
            
            _ownerMovement.OnLandedEvent.RemoveListener(HandleLanded);
        }

        private void HandleLanded()
        {
            Debug.Log($"Player Landing!!!!!!!!!!!!!!!!!!!!!!!");
            _airComboCnt = 0;
            _isBurst = false;
        }

        protected override void HandleBeforeDamageCalculate(DamageContext context)
        {
            if (targetAttacks is null || targetAttacks.Count == 0 || targetAttacks.Contains(context.AttackData))
            {
                modifier.Modify(context);
                
                _airComboCnt++;

                if (_airComboCnt >= burstCnt && _isBurst == false)
                {
                    _isBurst = true;
                    context.ReplaceAttackData(burstAttackData);
                    context.DamageModifiers.Add(HandleDamageModify);
                }
            }
        }

        private float HandleDamageModify(IDamageable damageable)
        {
            if (damageable is MonoBehaviour mono == false) return 0.0f;
            
            PoolingEffect effect = PoolManagerMono.Instance.Pop<PoolingEffect>(effectItem);
            effect.PlayVFX(mono.transform.position, Quaternion.identity, mono.transform);
            
            // todo 이거 지워
            HapticController.Play();

            return 0.0f;
        }
    }
}
