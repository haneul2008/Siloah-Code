using EventSystem;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Enemies.Summon.Jewels
{
    public class PurpleCrystal : MonoBehaviour
    {
        [SerializeField] private float attackTime = 8f;
        [SerializeField] private float rotateSpeed = 90f;
        [SerializeField] private float glowYValue = 1.564f;
        [SerializeField] private float baseYPos = -8.901f;
        [SerializeField] private Transform visualTrm;
        [SerializeField] private GameEventChannelSO bossChannel;
        [SerializeField] private Transform beamParent;

        [Header("Effect")]
        [SerializeField] private PoolItemSO effectItem;
        [SerializeField] private Vector3 effectPosition;
        [SerializeField] private GameEventChannelSO feedbackChannel;
        
        private bool _isSetting;
        private bool _isActive;
        private float _timer;

        public UnityEvent OnStartAttack;
        public UnityEvent OnEndAttack;
        
        private void Awake()
        {
            _isSetting = false;
            _isActive = false;
            _timer = 0;
            transform.position = new Vector3(transform.position.x, baseYPos, transform.position.z);
        }

        private void Start()
        {
            bossChannel.AddListener<CrystalInteractEvent>(HandleInteractCrystal);
        }

        private void OnDestroy()
        {
            bossChannel.RemoveListener<CrystalInteractEvent>(HandleInteractCrystal);
        }

        private void Update()
        {
            if (_isActive == false) return;

            _timer += Time.deltaTime;

            if (_timer >= attackTime)
            {
                _timer = 0;
                OffCrystal();
            }
        }
        
        private void FixedUpdate()
        {
            if (_isActive == false) return;
            
            beamParent.Rotate(Vector3.up, rotateSpeed * Time.fixedDeltaTime);
        }

        private void HandleInteractCrystal(CrystalInteractEvent evt)
        {
            if (_isSetting == false)
            {
                transform.position += Vector3.up * glowYValue;
                _isSetting = true;
            }
            else
            {
                OnStartAttack?.Invoke();    
                _isActive = true;
            }
            
            ApplyEffect();
        }
        
        private void OffCrystal()
        {
            ApplyEffect();
            
            transform.position += Vector3.down * glowYValue;
            
            OnEndAttack?.Invoke();
            _isActive = false;
            _isSetting = false;
        }
        
        private void ApplyEffect()
        {
            var evt = FeedbackEvents.EffectFeedbackEvent.Initializer(
                effectItem, transform.position + effectPosition, Quaternion.identity);
            feedbackChannel.RaiseEvent(evt);
        }
    }
}