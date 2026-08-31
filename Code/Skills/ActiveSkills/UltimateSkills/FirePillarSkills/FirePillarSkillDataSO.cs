using System.Collections.Generic;
using Code.Combat.Attacks;
using Code.Detectors.Datas;
using Code.Entities.FSM;
using Code.Skills.Core;
using Code.Statuses;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;
using UnityEngine.Serialization;

namespace Code.Skills.ActiveSkills.UltimateSkills.FirePillarSkills
{
    [CreateAssetMenu(fileName = "Fire pillar skill data", menuName = "SO/Skill/Ultimate/FirePillarSkillData", order = 0)]
    public class FirePillarSkillDataSO : ActiveSkillDataSO, IStateChangeable
    {
        [field: SerializeField] public StateChangeCondition Condition { get; private set; }
        [field: SerializeField] public StateDataSO StateData { get; private set; }
        [field: SerializeField] public bool IsPreInput { get; private set; }
        
        public PoolItemSO firePillarItem;
        public DetectorDataSO damageCasterData;
        public AttackDataSO attackData;
        public StatusPayLoad ignitePayLoad;
        public List<Vector3> spawnOffsets;

        public float spawnDelay;
        public float explosionDelay;
        public float pillarLifetime;
    }
}