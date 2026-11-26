using System;
using System.Collections.Generic;
using Code.UI;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.InGame.StageResult
{
    [DisallowMultipleComponent]
    public class RewardList : ViewBase
    {
        [Header("Data")]
        [SerializeField] private GameObject rewardItemPrefab;

        [Header("UI")]
        [SerializeField] private Transform itemRoot;
        [SerializeField] private UIViewElement element;
        [SerializeField] private float rewardDelay;

        private readonly List<RewardItem> _rewardItems = new List<RewardItem>();
        private RectTransform _rectTransform;

        public Action OnRewardShown;

        private void Awake()
        {
            Initialize();
            if (itemRoot == null)
                itemRoot = transform;

            _rectTransform = transform as RectTransform;
        }

        public void SetRewards(IEnumerable<string> rewards)
        {
            if (rewards == null)
            {
                ClearRewards();
                return;
            }

            bool hasAnyReward = false;
            if (rewardItemPrefab == null)
            {
                Debug.LogError($"{nameof(RewardList)} requires a reward item prefab.", this);
                ClearRewards();
                return;
            }

            int index = 0;
            foreach (string reward in rewards)
            {
                if (string.IsNullOrWhiteSpace(reward))
                    continue;

                hasAnyReward = true;
                RewardItem rewardItem = GetOrCreateRewardItem(index);
                if (rewardItem == null)
                {
                    ClearRewards();
                    return;
                }

                rewardItem.SetReward(reward);
                index++;
            }

            TrimExtraItems(index);
            gameObject.SetActive(hasAnyReward);
            RefreshLayout();
        }

        public void ClearRewards()
        {
            TrimExtraItems(0);
            gameObject.SetActive(false);
            RefreshLayout();
        }

        private RewardItem GetOrCreateRewardItem(int index)
        {
            if (index < _rewardItems.Count && _rewardItems[index] != null)
            {
                _rewardItems[index].gameObject.SetActive(true);
                return _rewardItems[index];
            }

            var root = itemRoot != null ? itemRoot : transform;
            var instance = Instantiate(rewardItemPrefab, root);
            var rewardItem = instance.GetComponent<RewardItem>();

            if (rewardItem == null)
            {
                Debug.LogError(
                    $"{nameof(RewardList)} rewardItemPrefab must contain {nameof(RewardItem)}.",
                    instance);
                Destroy(instance);
                return null;
            }

            if (index < _rewardItems.Count)
                _rewardItems[index] = rewardItem;
            else
                _rewardItems.Add(rewardItem);

            return rewardItem;
        }

        private void TrimExtraItems(int startIndex)
        {
            if (startIndex < 0)
                startIndex = 0;

            for (int i = startIndex; i < _rewardItems.Count; i++)
            {
                if (_rewardItems[i] != null)
                    Destroy(_rewardItems[i].gameObject);
            }

            if (startIndex < _rewardItems.Count)
                _rewardItems.RemoveRange(startIndex, _rewardItems.Count - startIndex);
        }

        private void RefreshLayout()
        {
            if (_rectTransform == null)
                _rectTransform = transform as RectTransform;

            if (_rectTransform == null)
                return;

            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(_rectTransform);
        }

        public async UniTask ShowRewards()
        {
            if (!gameObject.activeInHierarchy) return;
            await element.AddState(UIStringKeys.ShowKey);
            foreach (var reward in _rewardItems)
            {
                reward.OnRewardShown += HandleRewardShown;
                await reward.SetElementShow(true);
                await UniTask.WaitForSeconds(rewardDelay, true);
                reward.OnRewardShown -= HandleRewardShown;
            }
        }

        private void HandleRewardShown()
        {
                OnRewardShown?.Invoke();
        }

        public async  UniTask HideRewards()
        {
            if (!gameObject.activeInHierarchy) return;
            await element.RemoveState(UIStringKeys.ShowKey);
            foreach (var reward in _rewardItems)
                await reward.SetElementShow(false);
        }
    }
}
