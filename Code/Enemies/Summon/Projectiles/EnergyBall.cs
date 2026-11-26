using System.Collections;
using Ami.BroAudio;
using Code.Combat;
using Code.Contexts.Combats;
using Code.Detectors;
using Code.Enemies.Core;
using Code.Entities.StatSystem;
using Code.Extensions;
using Code.Utility;
using EventSystem;
using UnityEngine;

namespace Code.Enemies.Summon.Projectiles
{
    public class EnergyBall : EnemySummon
    {
        [SerializeField] private DamageCaster damageCaster;
        [SerializeField] private GameEventChannelSO feedbackChannel;
        [Space] 
        [SerializeField] private LayerMask whatIsPlayer;
        [SerializeField] private float speed = 1;
        [SerializeField] private float duration = 3;
        
        private EnergyBallSummonDataSO _energyBallData;
        private Coroutine _attackCoroutine;
        
        public override void SetEnemySummon(Enemy enemy, DamageModule damageModule, StatSO damageStat, EnemySummonDataSO summonData)
        {
            base.SetEnemySummon(enemy, damageModule, damageStat, summonData);

            _energyBallData = summonData as EnergyBallSummonDataSO;
            
            damageCaster.StartCasting();
            
            Debug.Assert(_energyBallData != null, "_redJewelData != null");
        
            if (_attackCoroutine != null)
            {
                StopCoroutine(_attackCoroutine);
            }
            
            _attackCoroutine = StartCoroutine(AttackRoutine());
        }

        private IEnumerator AttackRoutine()
        {
            float timer = duration;
            Vector3 energyBallDir = Vector3.forward;
            
            Vector3 facingDir = EntityUtility.GetFacingDirection(_enemy);
            Vector3 targetPos = _enemy.PlayerFinder.Target.transform.position;
            targetPos.y = transform.position.y;
            energyBallDir = (targetPos - transform.position).normalized;
            
            if (targetPos.x < transform.position.x && facingDir == Vector3.right)
            {
                energyBallDir = Vector3.right;
            }
            else if (targetPos.x > transform.position.x && facingDir == Vector3.left)
            {
                energyBallDir = Vector3.left;
            }
        
            while (timer > 0)
            {
                timer -= Time.deltaTime;

                transform.position += energyBallDir * speed * Time.deltaTime;
                yield return null; 
            }
        
            _attackCoroutine = null;
            Explosion();
            Release();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.IsSameLayer(whatIsPlayer))
            {
                if (_attackCoroutine != null)
                {
                    StopCoroutine(_attackCoroutine);
                    _attackCoroutine = null;
                }
                    
                Explosion();
                Release();
            }
        }

        private void Explosion()
        {
            DamageContext damageContext = _damageModule.GetDamageContext(
                _damageStat, _energyBallData.attackData, _enemy, this,  out var isCritical);
            damageCaster.CastDamage(_energyBallData.detectorData, damageContext, out _);
            
            if (_energyBallData.soundId.IsValid())
                BroAudio.Play(_energyBallData.soundId);

            if (_energyBallData.impulseData != null)
            {
                var effectEvt = FeedbackEvents.EffectFeedbackEvent.Initializer(
                    _energyBallData.effectPoolItem, transform.position + _energyBallData.effectPosition, Quaternion.identity);
                feedbackChannel.RaiseEvent(effectEvt);
                
                var impulseEvt = FeedbackEvents.ImpulseFeedbackEvent.Initializer(_energyBallData.impulseData);
                feedbackChannel.RaiseEvent(impulseEvt);
            }
        }
    }
}