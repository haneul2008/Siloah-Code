using System;
using System.Collections.Generic;
using Code.Combat;
using Code.Combat.Attacks;
using Code.Contexts;
using Code.Contexts.Combats;
using Code.Contexts.Summons;
using Code.Detectors;
using Code.Detectors.Datas;
using Code.Effects;
using Code.Skills.Core;
using Code.Summons.Base;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Skills.ActiveSkills.DefaultSouls.DarknessSkills.TeleportSkills
{
    public class BaseDamageObject : MonoBehaviour, IContextSetUp<DamageContext>, IAttackable
    {
        public UnityEvent OnAttackEvent;
        public UnityEvent OnAttackSuccess; 
        public Transform AttackerTrm => transform;

        [SerializeField] private DetectorDataSO damageCasterData;
        [SerializeField] private PlayParticleVFX effect;
        [SerializeField] private DamageCaster damageCaster;

        public virtual void SetUp(DamageContext context)
        {
            effect.PlayVFX(transform.position, Quaternion.identity);
            
            if(damageCaster == null) return;
            
            damageCaster.StartCasting();
            damageCaster.CastDamage(damageCasterData, context, out HashSet<IDamageable> hits);
            
            OnAttackEvent?.Invoke();
            
            if(hits.Count > 0)
                OnAttackSuccess?.Invoke();
        }

        public virtual void Release()
        {
            Destroy(gameObject);
        }
    }
}