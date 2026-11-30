using DependencyInjection.Runtime;
using System;
using System.Collections;
using System.Collections.Generic;
using Code.Contexts.Combats;
using Code.Contexts.Summons;
using Code.Entities.Modules;
using Code.Modules;
using Code.Skills.Core;
using Code.Utility;
using UnityEngine;
using Work.Common.Core.GondrLib.ObjectPool.RunTime;

namespace Code.Skills.ActiveSkills.UltimateSkills.FirePillarSkills
{
    public class FirePillarSkill : ActiveSkill<FirePillarSkillDataSO>
    {
        [Inject] private PoolManagerMono _poolManager;

        [SerializeField] private Transform spawnTrm;

        private readonly HashSet<FirePillar> _pillars = new HashSet<FirePillar>();
        private WaitForSeconds _spawnDelayWs;

        public override void InitializeSkill(ModuleOwner owner, SkillDataSO skillData)
        {
            base.InitializeSkill(owner, skillData);

            _spawnDelayWs = new WaitForSeconds(_castedData.spawnDelay);
        }

        protected override void ExecuteSkill()
        {
            StartCoroutine(SpawnPillars());
            
            DoEndSkill(_castedData.pillarLifetime, Release);
        }

        private IEnumerator SpawnPillars()
        {
            Vector3 spawnPos = spawnTrm.position;
            float ownerDir = EntityUtility.GetFacingDirection(_entity).x;
            float knockbackDir = ownerDir * -1f;
            
            DamageContext dmgContext = CalculateDamage(_castedData.attackData, null, out _, true, knockbackDir);
            SkillSummonContext summonContext = GetSummonContext(spawnTrm.position, transform.eulerAngles, dmgContext);
            
            foreach (Vector3 offset in _castedData.spawnOffsets)
            {
                FirePillar firePillar = _poolManager.Pop<FirePillar>(_castedData.firePillarItem);

                Vector3 targetPos = spawnPos + new Vector3(offset.x * ownerDir, offset.y, offset.z);
                summonContext.Position = targetPos;
                dmgContext.Attacker = firePillar;
                
                firePillar.SetUp(summonContext);
                _pillars.Add(firePillar);

                yield return _spawnDelayWs;
            }
        }

        public override void EndImmediately()
        {
            base.EndImmediately();
            
            Release();
        }

        private void Release()
        {
            foreach (FirePillar pillar in _pillars)
            {
                pillar.Release();
            }
            
            _pillars.Clear();
        }

        private void OnDrawGizmos()
        {
            if(SkillData is null || SkillData is FirePillarSkillDataSO castedData == false) return;

            Gizmos.color = Color.cyan;
                
            foreach (Vector3 offset in castedData.spawnOffsets)
            {
                Gizmos.DrawSphere(spawnTrm.position + offset, 0.3f);
            }
        }
    }
}