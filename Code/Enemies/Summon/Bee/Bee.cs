using System;
using Code.Combat;
using Code.Contexts.Combats;
using Code.Detectors;
using Code.Enemies.Core;
using Code.Entities.StatSystem;
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Code.Enemies.Summon.Bee
{
    public class Bee : EnemySummon
    {
        [SerializeField] private DamageCaster damageCaster;
        
        private BeeSummonDataSO _beeSummonData;
        private float _timer;
        private bool _isCanMove;
        
        public override void Initialize()
        {
            base.Initialize();
        }
        
        public override void SetEnemySummon(Enemy enemy, DamageModule damageModule, StatSO damageStat, EnemySummonDataSO summonData)
        {
            base.SetEnemySummon(enemy, damageModule, damageStat, summonData);
            _beeSummonData = summonData as BeeSummonDataSO;
            damageCaster.StartCasting();
            _timer = 0;
            _isCanMove = false;

            float targetYAngle = _enemy.PlayerFinder.Target.transform.position.x > transform.position.x ? 0 : 180;
            transform.eulerAngles = new Vector3(0, targetYAngle, 0);
            
            SetBee();
        }

        private async void SetBee()
        {
            float zPos = transform.position.z + (Random.Range(-_beeSummonData.zRandomOffset, _beeSummonData.zRandomOffset));
            transform.DOMoveZ(zPos, _beeSummonData.spawnDuration);
            float yPos = transform.position.y + _beeSummonData.spawnMoveY;
            await transform.DOMoveY(yPos, _beeSummonData.spawnDuration).AsyncWaitForCompletion();
            await Awaitable.WaitForSecondsAsync(0.8f);
            _isCanMove = true;
        }

        private void Update()
        {
            if (_isCanMove == false) return;
            
            _timer += Time.deltaTime;
            transform.position += transform.right * (_beeSummonData.moveSpeed * Time.deltaTime);
            
            DamageContext damageContext = _damageModule.GetDamageContext(
                _damageStat, _beeSummonData.attackData, _enemy, this,  out var isCritical);
            damageCaster.CastDamage(_beeSummonData.detectorData, damageContext, out _);
            
            if (_timer >= _beeSummonData.lifeTime)
            {
                Release();
            }
        }
    }
}