using Code.Collectibles.CollectableItems;
using DG.Tweening;
using EventSystem;
using UnityEngine;

namespace Code.Parts
{
    public class PartItem : SelfCollectableItem
    {
        [SerializeField] private GameEventChannelSO skillChannel;
        [SerializeField] private PartDataSO partData;
        [Space]
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Transform visualTrm;
        [SerializeField] private float selectScaleSize = 1.2f;
        

        protected override void Awake()
        {
            base.Awake();
            
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        public override void CollectComplete()
        {
            var evt = SkillEvents.PartActiveEvent.Initializer(partData, true);
            skillChannel.RaiseEvent(evt); 
            
            _collider.enabled = true;
            SetActive(gameObject, false);
        }

        public override void Select(bool isSelect)
        {
            float scale = isSelect ? selectScaleSize : 1f;
            
            visualTrm.DOKill();
            visualTrm.DOScale(Vector3.one * scale, 0.2f).SetEase(Ease.OutSine);
            
            base.Select(isSelect);
        }

        private void SetActive(GameObject obj, bool isActive) => obj.SetActive(isActive);

        private void OnValidate()
        {
            if(spriteRenderer == null) 
                return;
            
            if (partData != null)
            {
                spriteRenderer.sprite = partData.partVisual;
            }
            else
            {
                spriteRenderer.sprite = null;
            }
        }
    }
}