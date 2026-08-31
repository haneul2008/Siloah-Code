using Code.Combat.Attacks;
using Code.Detectors.Datas;
using Code.Entities.FSM;
using Code.Skills.Core;
using Code.Statuses;
using UnityEngine;

namespace Code.Skills.ActiveSkills.WaterSouls.WaterLaserSkills
{
    [CreateAssetMenu(fileName = "Water laser skill data", menuName = "SO/Skill/WaterLaserSkillData", order = 0)]
    public class WaterLaserSkillDataSO : ActiveSkillDataSO, IStateChangeable
    {
        [field: SerializeField] public StateChangeCondition Condition { get; private set; }
        [field: SerializeField] public StateDataSO StateData { get; private set; }
        [field: SerializeField] public bool IsPreInput { get; private set; }

        public GameObject waterLaserPrefab;
        public AttackDataSO attackData;
        public StatusPayLoad slowStatusPayLoad;
        public DetectorDataSO damageCasterData;
        public float duration;
    }
}