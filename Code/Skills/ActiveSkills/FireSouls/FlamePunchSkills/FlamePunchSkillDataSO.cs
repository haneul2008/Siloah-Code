using Code.Combat.Attacks;
using Code.Detectors.Datas;
using Code.Entities.FSM;
using Code.Skills.Core;
using Code.Statuses;
using Code.Summons.Projectiles;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;

namespace Code.Skills.ActiveSkills.FireSouls.FlamePunchSkills
{
    [CreateAssetMenu(fileName = "Flame paunch skill data", menuName = "SO/Skill/FlamePaunch", order = 0)]
    public class FlamePunchSkillDataSO : ActiveSkillDataSO, IStateChangeable
    {
        [field: SerializeField] public StateChangeCondition Condition { get; private set; }
        [field: SerializeField] public StateDataSO StateData { get; private set; }
        [field: SerializeField] public bool IsPreInput { get; private set; }
        
        public PoolItemSO hitEffectItem;
        public PoolItemSO projectileItem;
        public ProjectileDataSO projectileData;

        public DetectorDataSO paunchCasterData;
        public MovementAttackDataSO paunchAttackData;

        public DetectorDataSO splashFlameCasterData;
        public AttackDataSO splashFlameAttackData;

        public StatusPayLoad ignitePayLoad;
    }
}