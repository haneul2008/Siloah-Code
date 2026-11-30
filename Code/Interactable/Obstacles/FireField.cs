using DependencyInjection.Runtime;
using System.Collections.Generic;
using Code.Detectors;
using Code.Detectors.Datas;
using Code.Effects;
using Code.Statuses;
using Feedbacks.Decals;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;
using UnityEngine.Events;
using Work.Common.Core.GondrLib.ObjectPool.RunTime;

namespace Code.Interactable.Obstacles
{
    public class FireField : MonoBehaviour, IPoolable
    {
        public UnityEvent OnStartField;
        public UnityEvent OnEndField;
        
        [field: SerializeField] public PoolItemSO PoolItem { get; private set; }
        public GameObject GameObject => gameObject;
        
        [SerializeField] private float duration;
        
        [Inject] private PoolManagerMono _poolManager;
        [SerializeField] private PoolItemSO fireFieldEffectItem;
        [SerializeField] private WarningFeedbackDecal warningDecal;
        [SerializeField] private SphereCollider sphereCollider;

        [Header("Status")]
        [SerializeField] private StatusApplyCaster statusCaster;
        [SerializeField] private DetectorDataSO detectorData;
        [SerializeField] private List<StatusPayLoad> applyStatusTypeList;

        [Header("Ground Check")] 
        [SerializeField] private LayerMask groundLayer;

        private bool _isStartField = false;
        private float _startTime;
        private Pool _myPool;
        
        
        public void SetUpPool(Pool pool)
        {
            _myPool = pool;
        }

        public void ResetItem()
        { }
        
        private void Update()
        {
            if (_isStartField && Time.time > _startTime + duration)
            { 
                OnEndField?.Invoke();
                _myPool.Push(this);
            }
        }

        public void StartField()
        {
            Vector3 pos = transform.position;
            pos.y += 0.3f; 
            
            Ray ray =  new Ray(pos, Vector3.down);
            if (Physics.Raycast(ray, out RaycastHit hit, 50, groundLayer))
            {
                transform.position = hit.point;
            }
            
            warningDecal.SetSize(detectorData.radius);
            sphereCollider.radius = detectorData.radius;
            
            var vfx = _poolManager.Pop<PoolingEffect>(fireFieldEffectItem);
            if (vfx != null)
            {
                var particles = vfx.transform.GetComponentsInChildren<ParticleSystem>();
                foreach (ParticleSystem effect in particles)
                {
                    ParticleSystem.ShapeModule module = effect.shape;
                    module.radius = detectorData.radius;
                }

                vfx.SetDuration(duration + 1f);
                vfx.PlayVFX(transform.position, Quaternion.identity);
            }

            _startTime = Time.time;
            _isStartField = true;
            
            OnStartField?.Invoke();
        }
        
        private void OnTriggerStay(Collider other)
        {
            if (!_isStartField) return;
            
            foreach (var status in applyStatusTypeList)
            {
                statusCaster.Clear();
                statusCaster.CastHandler(status);
            }
        }
    }
}