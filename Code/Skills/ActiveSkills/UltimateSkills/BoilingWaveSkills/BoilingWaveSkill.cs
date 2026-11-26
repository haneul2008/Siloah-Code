using Code.Contexts.Combats;
using Code.Contexts.Projectiles;
using Code.Skills.Core;
using Code.Summons.Projectiles;
using Code.Utility;
using UnityEngine;

namespace Code.Skills.ActiveSkills.UltimateSkills.BoilingWaveSkills
{
    public class BoilingWaveSkill : ActiveSkill<BoilingWaveSkillDataSO>
    {
        [SerializeField] private Transform fireTrm;
        
        protected override void ExecuteSkill()
        {
            GameObject instance = Instantiate(_castedData.wavePrefab);
            BoilingWave wave = instance.GetComponent<BoilingWave>();
            
            Vector3 dir = EntityUtility.GetFacingDirection(_entity);

            ProjectileContext context = new ProjectileContext(_entity, fireTrm.position, transform.eulerAngles,
                this, dir);
            
            wave.SetUp(context);
            
            OnSkillEndEvent?.Invoke(this);
        }
    }
}