using System.Collections.Generic;
using Code.Collectibles.CollectableItems;
using Code.Souls.Core;
using DG.Tweening;
using EventSystem;
using UnityEngine;
using UnityEngine.U2D.Animation;

namespace Code.Souls.SoulPieces
{
    public class SoulPiece : SelfCollectableItem
    {
        [Header("Data")]
        [SerializeField] private GameEventChannelSO skillChannel;
        [SerializeField, Tooltip("0번이 Visual입니다.")] private List<SoulDataSO> targetSoulDataList;
        public IReadOnlyList<SoulDataSO> TargetSoulDataList => targetSoulDataList;

        [Header("Visual")]
        [SerializeField] private SpriteLibrary visualLibrary;
        [SerializeField] private Transform visualTrm;
        [SerializeField] private float selectScaleSize = 1.2f;

        public override void CollectComplete()
        {
            foreach (var soulData in targetSoulDataList)
            {
                var evt = SkillEvents.SoulActiveEvent.Initializer(soulData, true);
                skillChannel.RaiseEvent(evt);
            }
            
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
            if (targetSoulDataList == null || targetSoulDataList.Count == 0) return;
            
            if (targetSoulDataList[0] != null && visualLibrary != null)
            {
                visualLibrary.spriteLibraryAsset = targetSoulDataList[0].auraData.petSpriteLibraryData;
            }
            else
            {
                visualLibrary.spriteLibraryAsset = null;
            }
        }
    }
}