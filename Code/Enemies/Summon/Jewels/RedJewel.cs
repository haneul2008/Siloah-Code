using System.Collections.Generic;
using System.Threading.Tasks;
using Ami.BroAudio;
using Code.Combat;
using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Detectors;
using Code.Enemies.Core;
using Code.Entities;
using Code.Entities.StatSystem;
using Code.Players;
using EventSystem;
using UnityEngine;

namespace Code.Enemies.Summon.Jewels
{
    public class RedJewel : Jewel, IDamageable
    {
        [SerializeField] private List<AttackDataSO> playerAttackDataList;
        [SerializeField] private DamageCaster damageCaster;
        [SerializeField] private GameEventChannelSO feedbackChannel;

        private RedJewelSummonDataSO _redJewelData;
        private Material _material;
        private bool _isBlinking;
        private static readonly int IsBlinkId = Shader.PropertyToID("_IsBlink");
        
        public override void SetEnemySummon(Enemy enemy, DamageModule damageModule, StatSO damageStat, EnemySummonDataSO summonData)
        {
            base.SetEnemySummon(enemy, damageModule, damageStat, summonData);
            
            if (_redJewelData == null)
                _redJewelData = summonData as RedJewelSummonDataSO;
            if (_material == null)
                _material = _visual.material;
            _material.SetFloat(IsBlinkId, 0f);
            
            Debug.Assert(_redJewelData != null, "_redJewelData != null");

            damageCaster.StartCasting();
            Attack();
        }

        protected override async void Attack()
        {
            base.Attack();
            Vector3 pos = _redJewelData.centerPos + new Vector3(
                Random.Range(-_redJewelData.landingOffset, _redJewelData.landingOffset), 0, 
                Random.Range(-_redJewelData.landingOffset, _redJewelData.landingOffset));
            pos.y = _redJewelData.yPos;
            
            await ThrowTo(pos);

            transform.position += Vector3.up * 0.13f;
            SetClampRotate(-50f, 50f);

            _isBlinking = true;
            await Blink();
            _isBlinking = false;
            _visual.enabled = false;
            decalShadow.gameObject.SetActive(false);
            
            Explosion();
            
            await Awaitable.WaitForSecondsAsync(ReleaseDuration);
            Release();
        }

        private async Task Blink()
        {
            const float startDelay = 1f;
            const float duration = 4f;
            const float startInterval = 0.5f;
            const float endInterval = 0.05f;

            float elapsed = 0f;
            float nextBlinkTime = 0f;
            bool isBlink = false;

            await Awaitable.WaitForSecondsAsync(startDelay);
            
            while (elapsed < duration)
            {
                if (elapsed >= nextBlinkTime)
                {
                    isBlink = !isBlink;
                    _material.SetFloat(IsBlinkId, isBlink ? 1f : 0f);

                    float interval = Mathf.Lerp(startInterval, endInterval, elapsed / duration);
                    nextBlinkTime = elapsed + interval;
                }

                await Awaitable.NextFrameAsync(); // todo 코루틴으로 바꿔야 할 수도 있음
                elapsed += Time.deltaTime;
            }

            _material.SetFloat(IsBlinkId, 0f);
        }


        private void Explosion()
        {
            CastDamage();
            
            if (_redJewelData.soundId.IsValid())
                BroAudio.Play(_redJewelData.soundId);
            
            Impulse();

            ApplyEffect();
        }

        private void CastDamage()
        {
            if (_jeweler.IsDead) return;

            DamageContext damageContext = _damageModule.GetDamageContext(
                _damageStat, _redJewelData.attackData, _enemy, this, out var isCritical);
            damageCaster.CastDamage(_redJewelData.detectorData, damageContext, out _);
        }

        private void ApplyEffect()
        {
            var evt = FeedbackEvents.EffectFeedbackEvent.Initializer(
                _redJewelData.effectPoolItem, transform.position + _redJewelData.effectPosition, Quaternion.identity);
            feedbackChannel.RaiseEvent(evt);
        }

        private void Impulse()
        {
            var evt = FeedbackEvents.ImpulseFeedbackEvent.Initializer(_redJewelData.impulseData);
            feedbackChannel.RaiseEvent(evt);
        }

        public bool TakeDamage(IDamageContext context)
        {
            // 플레이어 공격이 아니면 스킵
            if (context.Attacker is not Player) return false;
            if (_isBlinking == false) return false;
            
            foreach (AttackDataSO attackData in playerAttackDataList)
            {
                // 플레이어 평타 공격중 하나라면 튕기기
                if (context.AttackData == attackData)
                {
                    _isBlinking = false;
                    ReThrowJewel();
                    return true;
                }
            }

            return false;
        }

        private void ReThrowJewel()
        {
            
            Debug.Log("ReThrowJewel");
        }

        private void SetClampRotate(float minAngle, float maxAngle)
        {
            Vector3 eulerAngles = _visual.transform.eulerAngles;
            float zAngle = Mathf.DeltaAngle(0f, eulerAngles.z);

            eulerAngles.z = Mathf.Clamp(zAngle, minAngle, maxAngle);
            _visual.transform.eulerAngles = eulerAngles;
        }
    }
}
