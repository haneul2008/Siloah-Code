using Code.Entities.FSM;
using Code.Skills.Core;
using Code.Summons.Projectiles;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;

namespace Code.Skills.ActiveSkills.WaterSouls.VortexSkills
{
    [CreateAssetMenu(fileName = "Vortex skill data", menuName = "SO/Skill/VortexSkill", order = 0)]
    public class VortexSkillDataSO : ActiveSkillDataSO, IStateChangeable
    {
        [field:SerializeField] public StateChangeCondition Condition { get; private set; }
        [field:SerializeField] public StateDataSO StateData { get; private set; }
        [field:SerializeField] public bool IsPreInput { get; private set; }
        
        public PoolItemSO projectileItem;
    }
}