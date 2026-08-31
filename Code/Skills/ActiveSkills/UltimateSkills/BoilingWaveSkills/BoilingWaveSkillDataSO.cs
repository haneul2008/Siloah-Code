using Code.Skills.Core;
using Code.Summons.Projectiles;
using UnityEngine;

namespace Code.Skills.ActiveSkills.UltimateSkills.BoilingWaveSkills
{
    [CreateAssetMenu(fileName = "Boiling wave skill data", menuName = "SO/Skill/Ultimate/BoilingWaveSkillData", order = 0)]
    public class BoilingWaveSkillDataSO : ActiveSkillDataSO
    {
        public GameObject wavePrefab;
        public ProjectileDataSO waveProjectileData;
    }
}