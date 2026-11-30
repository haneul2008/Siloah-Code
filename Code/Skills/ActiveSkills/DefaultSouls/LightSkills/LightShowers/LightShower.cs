using DependencyInjection.Runtime;
using System;
using System.Collections;
using System.Collections.Generic;
using Code.Contexts.Summons;
using Code.Detectors;
using Code.Detectors.Datas;
using Code.Detectors.Detections;
using Code.Extensions;
using Code.Skills.Core;
using Code.Utility;
using Code.Utility.Properties.Shaders;
using DG.Tweening;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;
using UnityEngine.Events;
using Work.Common.Core.GondrLib.ObjectPool.RunTime;

namespace Code.Skills.ActiveSkills.DefaultSouls.LightSkills.LightShowers
{
    public class LightShower : SkillSummon<LightShowerDataSO>
    {
        [Inject] private PoolManagerMono _poolManager;

        public UnityEvent OnMeteorSpawnEvent;
        public UnityEvent OnFinalMeteorSpawnEvent;
        
        [SerializeField] private TargetDetector detector;
        [SerializeField] private DetectorDataSO targetDetectorData;

        private ShaderPropertyModule _propertyModule;
        private Tween _emissionTween;
        private WaitForSeconds _waitTerm;
        private readonly Queue<GameObject> _targets = new Queue<GameObject>();
        private bool[] _targetingIdx;

        public override void SetUp(SkillSummonContext context)
        {
            base.SetUp(context);

            Init();
            ChangeDissolveTo(0, _castedData.ringDissolveDuration, () => StartCoroutine(ShowerCoroutine()));
        }

        private void Init()
        {
            _waitTerm = new WaitForSeconds(_castedData!.meteorTerm);
            transform.localScale = Vector3.one * _castedData.showerRange;
            _targetingIdx = new bool[_castedData.meteorCnt];

            _propertyModule = GetModule<ShaderPropertyModule>();
            _propertyModule.SetValue(_castedData.dissolveProperty, 1f);
        }

        private void OnDestroy()
        {
            _emissionTween?.Kill();
            StopAllCoroutines();
        }

        private IEnumerator ShowerCoroutine()
        {
            DetectAndSetTargeting();

            for (int i = 0; i < _castedData.meteorCnt; ++i)
            {
                yield return _waitTerm;
                Vector3 targetPos = GetTargetPos(_targetingIdx[i]);
                PopMeteor(_castedData.meteorItem, targetPos);
                OnMeteorSpawnEvent?.Invoke();
            }

            yield return new WaitForSeconds(_castedData.finalMeteorTerm);
            PopMeteor(_castedData.finalMeteorItem, transform.position);
            OnFinalMeteorSpawnEvent?.Invoke();

            yield return new WaitForSeconds(_castedData.ringDissolveStartDelay);
            ChangeDissolveTo(1, _castedData.ringDissolveDuration, Release);
        }

        private void DetectAndSetTargeting()
        {
            detector.CheckTargetDetected(targetDetectorData, out HashSet<DetectContext> detectedTargets);
            
            foreach (DetectContext target in detectedTargets)
                _targets.Enqueue(target.Collider.gameObject);

            for (int i = 0; i < detectedTargets.Count; ++i)
            {
                if (i > _castedData.meteorCnt) break;

                _targetingIdx[i] = true;
            }

            _targetingIdx.Shuffle(100);
        }

        private void PopMeteor(PoolItemSO item, Vector3 targetPos)
        {
            LightMeteor meteor = _poolManager.Pop<LightMeteor>(item);
            _damageContext.Attacker = meteor;
            SkillSummonContext context = new SkillSummonContext(this, targetPos, Vector3.zero
                , _attackSource, _castedData, _damageContext);
            meteor.SetUp(context);
        }

        private void ChangeDissolveTo(float endValue, float duration, Action onComplete = null)
        {
            _emissionTween = _propertyModule.SetValueTo(_castedData.dissolveProperty,
                endValue, duration, onComplete);
        }

        private Vector3 GetTargetPos(bool isTargeting)
        {
            if (isTargeting)
            {
                Vector3 targetPos = _targets.Dequeue().transform.position;
                targetPos.y = transform.position.y;

                if (Vector3.Distance(targetPos, transform.position) < _castedData.detectRange)
                    return targetPos;
            }
            
            return transform.position + MathUtility.UniformDonutPoint(_castedData.meteorSpawnMinRadius, _castedData.meteorSpawnMaxRadius);
        }

        public override void Release()
        {
            base.Release();
            Destroy(gameObject);
        }
    }
}
