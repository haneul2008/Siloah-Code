using System.Collections.Generic;
using Code.Skills.Core;
using Code.Utility.Properties;
using DG.Tweening;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;

namespace Code.Skills.ActiveSkills.DefaultSouls.DarknessSkills.ShadowSpawnSkills
{
    [CreateAssetMenu(fileName = "Shadow spawn skill data", menuName = "SO/Skill/ShadowSpawnSkill", order = 0)]
    public class ShadowSpawnSkillDataSO : ActiveSkillDataSO
    {
        [Header("Shadow settings")]
        public GameObject shadowPrefab;
        public PropertyDataSO trackingAnim;
        public PropertyDataSO phaseProperty;
        public List<PropertyDataSO> recordTargetAnims;
        public float phaseSpeed;
        public float spawnDuration;
        public float actionDelay;
        
        [Header("Tracking settings")]
        public Vector3 trackingOffset;
        public float trackingFactor;

        [Header("Attack settings")]
        public float rushSpeed;
        public Vector3 attackOffset;
        public float attackEndDelay;
        public float damageMultiplier;
        
        [Header("After image settings")]
        public PoolItemSO afterImageItem;
        public float afterImageSpawnDelay;
        public float afterImageDuration;
        public float afterImageFadeTime;
    }
}