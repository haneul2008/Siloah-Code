using DependencyInjection.Runtime;
using Code.Combat;
using Code.Contexts.Combats;
using Code.Contexts.Projectiles;
using Code.Effects;
using Code.Extensions;
using Code.Statuses;
using Code.Summons.Projectiles;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;
using Work.Common.Core.GondrLib.ObjectPool.RunTime;

namespace Code.Skills.ActiveSkills.UltimateSkills.BoilingWaveSkills
{
    //나중에 리팩토링 하기
    public class BoilingWave : Projectile
    {
        [Inject] private PoolManagerMono _poolManager;

        [SerializeField] private StatusPayLoad statusPayLoad;
        [SerializeField] private PoolItemSO transitionEffect;

        public override void SetUp(ProjectileContext context)
        {
            base.SetUp(context);
            
            PlayTransitionEffect(transform.position);
        }

        public override void Release()
        {
            PlayTransitionEffect(transform.position);
            
            base.Release();
        }
        
        protected override void CastDamage(GameObject target)
        {
            if(target.IsSameLayer(projectileData.targetLayer) == false) return;
            
            if(damageCaster.ApplyDamageAndKnockBack(target.transform, _damageContext, out IDamageable damageable) == false) return;

            if (damageable is IStatusHandler statusHandler)
            {
                statusHandler.ApplyStatus(statusPayLoad);
            }
        }

        private void PlayTransitionEffect(Vector3 pos)
        {
            if(transitionEffect == null) return;
            PoolingEffect effect = _poolManager.Pop<PoolingEffect>(transitionEffect);
            effect.PlayVFX(pos, Quaternion.identity);
        }
    }
}