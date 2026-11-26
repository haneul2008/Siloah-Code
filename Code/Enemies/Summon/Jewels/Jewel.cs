using Code.Combat;
using Code.Enemies.Core;
using Code.Enemies.Core.BossSystem.Bosses;
using Code.Entities.Modules;
using Code.Entities.StatSystem;
using Lofelt.NiceVibrations;
using UnityEngine;

namespace Code.Enemies.Summon.Jewels
{
    public abstract class Jewel : EnemySummon
    {
        [field:SerializeField] public SpriteDecalShadow decalShadow { get; private set; }
        [SerializeField] private AnimationCurve heightCurve;
        [SerializeField] private HapticClip hapticClip;
        [SerializeField, Range(0f, 1f)] private float hapticStrength = 0.5f;
        [SerializeField] private float baseDuration = 5f;
        [SerializeField] private float arcHeight = 2.0f;
        
        protected SpriteRenderer _visual;
        protected float _rotateSpeed;
        protected JewelerBoss _jeweler;
        
        private const float TimePerDistance = 0.1f;
        private const float RotateSpeedMin = 85f;
        private const float RotateSpeedMax = 120f;
        protected const float ReleaseDuration = 5f;

        protected override void Awake()
        {
            base.Awake();
            
            _visual = GetComponentInChildren<SpriteRenderer>();
        }

        public override void SetEnemySummon(Enemy enemy, DamageModule damageModule, StatSO damageStat, EnemySummonDataSO summonData)
        {
            base.SetEnemySummon(enemy, damageModule, damageStat, summonData);
            
            _jeweler = _enemy as JewelerBoss;
            Debug.Assert(_jeweler != null, "jeweler is null");

            decalShadow.gameObject.SetActive(true);
            _visual.enabled = true;
        }

        protected virtual void Attack()
        {
            _rotateSpeed = Random.Range(RotateSpeedMin, RotateSpeedMax);
            _rotateSpeed *= Random.value > 0.5f ? -1 : 1;
        }

        protected async Awaitable ThrowTo(Vector3 to)
        {
            Vector3 from = transform.position;

            float xzDist = Vector2.Distance(
                new Vector2(from.x, from.z),
                new Vector2(to.x, to.z)
            );
    
            // 수평 거리를 기반으로 비행시간 산출
            //float duration = xzDist / duration;
            float duration = baseDuration + xzDist * TimePerDistance;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                // 프레임 오차로 인해 t가 1.0f를 초과해 순간이동하는 것을 방지
                float t = Mathf.Clamp01(elapsed / duration);

                // 2. X, Z축은 고저차의 간섭 없이 목적지까지 등속(직선) 이동
                float currentX = Mathf.Lerp(from.x, to.x, t);
                float currentZ = Mathf.Lerp(from.z, to.z, t);

                // 3. Y축은 시작 높이에서 도착 높이로 완만하게 선형 이동하면서,
                //    그 위에 heightCurve의 포물선 높이만 독립적으로 더해줌
                float currentY = Mathf.Lerp(from.y, to.y, t) + (heightCurve.Evaluate(t) * arcHeight);

                // 4. 최종 계산된 좌표 적용
                transform.position = new Vector3(currentX, currentY, currentZ);
                _visual.transform.Rotate(Vector3.forward * (_rotateSpeed * Time.deltaTime));

                await Awaitable.NextFrameAsync();
            }

            // 5. 목적지에 완전히 안착하도록 최종 오차 보정
            transform.position = to;
            if (hapticClip != null && hapticStrength > 0f)
            {
                HapticController.Load(hapticClip);
                HapticController.clipLevel = hapticStrength;
                HapticController.Play();
            }
        }
    }
}
