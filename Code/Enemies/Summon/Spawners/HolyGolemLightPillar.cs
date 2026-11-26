using System;
using Ami.BroAudio;
using Code.Combat;
using Code.Contexts.Combats;
using Code.Detectors;
using Code.Effects;
using Code.Enemies.Core;
using Code.Enemies.Summon.Projectiles;
using Code.Entities.StatSystem;
using UnityEngine;

namespace Code.Enemies.Summon.Spawners
{
    public class HolyGolemLightPillar : EnemySummon
    {
        [SerializeField] private DamageCaster damageCaster;
        [SerializeField] private PlayParticleVFX effect;
        
        [SerializeField] private float duration;
        
        private HolyGolemLightPillarDataSO _lightPillarData;
        
        public override void SetEnemySummon(Enemy enemy, DamageModule damageModule, StatSO damageStat, EnemySummonDataSO summonData)
        {
            base.SetEnemySummon(enemy, damageModule, damageStat, summonData);
            
            _lightPillarData = summonData as HolyGolemLightPillarDataSO;
            
            Debug.Assert(_lightPillarData != null, "_lightPillarData != null");
            
            damageCaster.StartCasting();
            Explosion();
        }
        
        

        private async void Explosion()
        {
            try
            {
                effect?.PlayVFX(transform.position, Quaternion.identity);
                if (_lightPillarData.soundId.IsValid())
                    BroAudio.Play(_lightPillarData.soundId);

                DamageContext damageContext = _damageModule.GetDamageContext(
                    _damageStat, _lightPillarData.attackData, _enemy, this,  out var isCritical);
                damageCaster.CastDamage(_lightPillarData.detectorData, damageContext, out _);
            
                await Awaitable.WaitForSecondsAsync(duration, destroyCancellationToken);
            
                Release();
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }
        }
    }
}
