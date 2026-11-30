using DependencyInjection.Runtime;
using Code.Contexts.Combats;
using Code.Contexts.Projectiles;
using Code.Skills.Core;
using Code.Summons.Base;
using Code.Summons.Projectiles;
using Code.Utility;
using UnityEngine;
using Work.Common.Core.GondrLib.ObjectPool.RunTime;

namespace Code.Skills.ActiveSkills.WaterSouls.VortexSkills
{
    public class VortexSkill : ActiveSkill<VortexSkillDataSO>
    {
        [Inject] private PoolManagerMono _poolManager;

        [SerializeField] private Transform fireTrm;
        
        protected override void ExecuteSkill()
        {
            Projectile projectile = _poolManager.Pop<Projectile>(_castedData.projectileItem);

            ProjectileContext context = new ProjectileContext(_entity, fireTrm.position, transform.eulerAngles,
                this, EntityUtility.GetFacingDirection(_entity));
            
            projectile.SetUp(context);
            projectile.OnReleaseEvent.AddListener(HandleProjectileRelease);
        }

        private void HandleProjectileRelease(Summon<ProjectileContext> projectile)
        {
            projectile.OnReleaseEvent.RemoveListener(HandleProjectileRelease);
            
            OnSkillEndEvent?.Invoke(this);
        }
    }
}