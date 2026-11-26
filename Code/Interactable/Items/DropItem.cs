using Code.Collectibles.CollectableItems;
using DG.Tweening;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;

namespace Code.Interactable.Items
{
    [RequireComponent(typeof(Rigidbody))]
    public abstract class DropItem : SelfCollectableItem, IPoolable
    {
        [Header("Visual")]
        [SerializeField] private Transform visualTrm;
        [SerializeField] private float selectScaleSize = 1.2f;

        [field: SerializeField] public PoolItemSO PoolItem { get; private set; }
        public GameObject GameObject => gameObject;
        protected Pool _myPool;
        
        protected Transform _interactedOwner;
        protected Rigidbody _rigidbody;
        protected bool _canCollect;
        
        protected override void Awake()
        {
            base.Awake();
            _rigidbody = GetComponent<Rigidbody>();
            Debug.Assert(_rigidbody != null, "AddMana: rigidbody is not found");
        }
        
        public void SetUpPool(Pool pool)
        {
            _myPool = pool;
        }

        public void ResetItem()
        {
            _canCollect = false;
            _rigidbody.useGravity = true;
            _collider.enabled = true;
        }
        
        public abstract override void CollectComplete();

        public override void Select(bool isSelect)
        {
            float scale = isSelect ? selectScaleSize : 1f;
            
            visualTrm.DOKill();
            visualTrm.DOScale(Vector3.one * scale, 0.2f).SetEase(Ease.OutSine);
            
            base.Select(isSelect);
        }
        
        public void AddForce(Vector3 force)
        {
            _rigidbody.AddForce(force, ForceMode.VelocityChange);
        }

        public override void Interact(Transform owner)
        {
            _interactedOwner = owner;
            base.Interact(owner);
        }
        
        private void OnCollisionStay(Collision collision)
        {
            if (_canCollect) return;
            
            if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
            {
                _canCollect = true;
                _rigidbody.linearVelocity = Vector3.zero;
                _rigidbody.useGravity = false;
            }
        }
    }
}