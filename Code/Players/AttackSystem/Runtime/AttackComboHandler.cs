using System;
using System.Collections.Generic;
using Code.Combat;
using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Detectors;
using Code.Detectors.Datas;
using Code.Entities;
using Code.Entities.Modules;
using Code.Entities.StatSystem;
using Code.Players.AttackSystem.Data;
using Code.Souls.Core;
using UnityEngine;

namespace Code.Players.AttackSystem.Runtime
{
    public class AttackComboHandler : MonoBehaviour
    {
        [field: SerializeField] public AttackComboDataSO AttackComboData { get; private set; } //인덱스가 콤보 순서
        [SerializeField] private DamageCaster damageCaster;

        private Entity _owner;
        private EntityRenderer _entityRenderer;
        private DamageModule _damageModule;
        private ISoulTypeSettable _soulTypeSettable;

        public void Initialize(Entity owner, ISoulTypeSettable soulTypeSettable)
        {
            _owner = owner;
            _entityRenderer = _owner.GetModule<EntityRenderer>();
            _damageModule = _owner.GetModule<DamageModule>();
            _soulTypeSettable = soulTypeSettable;

            Debug.Assert(_entityRenderer != null, "entity renderer is not found");
            Debug.Assert(_entityRenderer != null, "entity renderer is not found");
            Debug.Assert(_soulTypeSettable != null, "soul type settable item is not found");
        }

        public bool ComboAttack(int comboIdx, StatSO damageStat, out AttackActionDataSO actionData,
            out HashSet<IDamageable> hits, out Dictionary<IDamageable, Vector3> hitPoints, out bool isCritical)
        {
            if (comboIdx < 0 || comboIdx >= AttackComboData.MaxComboCount)
            {
                Debug.LogWarning($"index: {comboIdx} is out of range");
                actionData = null;
                hits = null;
                hitPoints = null;
                isCritical = false;
                return false;
            }

            actionData = AttackComboData[comboIdx];
            var damageContext = CreateDamageContext(damageStat, actionData.attackData);

            if (damageContext == null)
            {
#if UNITY_EDITOR
                Debug.LogWarning("Owner is not attacker or attackable");
#endif
                hits = null;
                hitPoints = null;
                isCritical = false;
                return false;
            }

            damageContext.UseCompactHitReaction = actionData.useCompactHitReaction;
            isCritical = damageContext.IsCritical;
            
            bool isHit = damageCaster.CastDamage(actionData.casterData, damageContext, out hits);
            hitPoints = new Dictionary<IDamageable, Vector3>();
            foreach (IDamageable hit in hits)
            {
                if (damageCaster.TryGetHitPoint(hit, out Vector3 hitPoint))
                    hitPoints[hit] = hitPoint;
            }
            return isHit;
        }
        
        public void InitializeCastDamage()
        {
            damageCaster.StartCasting();
        }

        public AttackDataSO GetCurrentAttackComboData(int comboIdx)
        {
            if (comboIdx < 0 || comboIdx >= AttackComboData.MaxComboCount)
            {
                Debug.LogWarning($"index: {comboIdx} is out of range");
                return null;
            }

            var comboData = AttackComboData[comboIdx];
            return comboData.attackData;
        }

        private DamageContext CreateDamageContext(StatSO damageStat, AttackDataSO attackData)
        {
            float lookAtXDir = _entityRenderer.IsFacingRight ? 1 : -1;

            DamageContext context = null;
            
            if (_owner.TryGetComponent(out IAttackSource attackSource) 
                && _owner.TryGetComponent(out IAttackable attackable))
            {
                context = _damageModule.GetDamageContext(
                    damageStat, attackData,
                    attackSource, attackable,
                    out _, true, lookAtXDir, _soulTypeSettable.CurrentSoulType
                );
            }
            
            return context;
        }

#if UNITY_EDITOR

        private void OnDrawGizmos()
        {
            if (UnityEditor.EditorApplication.isPlaying) return;
            if (AttackComboData == null || AttackComboData.MaxComboCount <= 0) return;

            Gizmos.color = Color.yellow;
            Vector3 originPos = transform.position;

            foreach (var data in AttackComboData.actions)
            {
                if (data == null) continue;

                Vector3 position = originPos + data.hitPoint;
                Gizmos.DrawSphere(position, 0.1f);
            }

            Gizmos.color = Color.red;
            foreach (var data in AttackComboData.actions)
            {
                if (data == null || data.casterData == null || data.attackData == null) continue;

                Vector3 position = originPos + data.casterData.localPosition;
                switch (data.casterData.detectorShapeType)
                {
                    case DetectorShapeType.OverlapSphere:
                        Gizmos.DrawWireSphere(position, data.casterData.radius);
                        break;
                    case DetectorShapeType.OverlapBox:
                        Gizmos.DrawWireCube(position, data.casterData.boxSize);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }

            Gizmos.color = Color.white;
        }

#endif
    }
}
