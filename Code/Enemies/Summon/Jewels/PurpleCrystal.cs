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
        [SerializeField] private Transform normalBeamParent;
        [SerializeField] private Transform angryBeamParent;

        [Header("Effect")]
        [SerializeField] private PoolItemSO effectItem;
        [SerializeField] private Vector3 effectPosition;
        [SerializeField] private GameEventChannelSO feedbackChannel;
        
        private bool _isSetting;
        private bool _isActive;
        private float _timer;
        private bool _isAngry;

        public UnityEvent<bool> OnStartAttack;
        public UnityEvent<bool> OnEndAttack;
        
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
            
            if (_isAngry)
                angryBeamParent.Rotate(Vector3.up, rotateSpeed * Time.fixedDeltaTime);
            else
                normalBeamParent.Rotate(Vector3.up, rotateSpeed * Time.fixedDeltaTime);
            
        }

        private void HandleInteractCrystal(CrystalInteractEvent evt)
        {
            _isAngry = evt.jeweler.IsAngry;
            
            if (_isSetting == false)
            {
                if (_isAngry)
                {
                    angryBeamParent.gameObject.SetActive(true);
                    angryBeamParent.rotation = Quaternion.identity;
                }
                else
                {
                    normalBeamParent.gameObject.SetActive(true);
                    normalBeamParent.rotation = Quaternion.identity;
                }
                
                transform.position += Vector3.up * glowYValue;
                _isSetting = true;
            }
            else
            {
                OnStartAttack?.Invoke(_isAngry);    
                _isActive = true;
            }
            
            ApplyEffect();
        }
        
        private void OffCrystal()
        {
            ApplyEffect();
            
            transform.position += Vector3.down * glowYValue;
            
            OnEndAttack?.Invoke(_isAngry);
            _isActive = false;
            _isSetting = false;
            
            if (_isAngry)
                angryBeamParent.gameObject.SetActive(false);
            else
                normalBeamParent.gameObject.SetActive(false);
        }
        
        private void ApplyEffect()
        {
            var evt = FeedbackEvents.EffectFeedbackEvent.Initializer(
                effectItem, transform.position + effectPosition, Quaternion.identity);
            feedbackChannel.RaiseEvent(evt);
        }
    }
}