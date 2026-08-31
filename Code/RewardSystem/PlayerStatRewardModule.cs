using System;
using Code.Entities.StatSystem;
using Code.Modules;
using UnityEngine;

namespace Code.Rewards
{
    public class PlayerStatRewardModule : MonoBehaviour, IModule
    {
        public event Action<StatRewardDataSO> OnRewardGranted;

        private EntityStatCompo _statCompo;

        public void Initialize(ModuleOwner owner)
        {
            _statCompo = owner.GetModule<EntityStatCompo>();
            Debug.Assert(_statCompo != null, "Player stat reward module: stat component is null");
        }

        public bool CanGrant(StatRewardDataSO rewardData)
        {
            if (_statCompo == null || rewardData == null || rewardData.StatRewards.Count == 0)
                return false;

            foreach (StatRewardEntry reward in rewardData.StatRewards)
            {
                if (reward == null || reward.Stat == null || reward.Amount <= 0f)
                    return false;

                if (!_statCompo.TryGetStat(reward.Stat, out _))
                    return false;
            }

            return true;
        }

        public bool TryGrant(StatRewardDataSO rewardData)
        {
            if (!CanGrant(rewardData))
            {
                Debug.LogWarning($"Stat reward could not be granted: " +
                                 $"{(rewardData == null ? "null" : rewardData.name)}", this);
                return false;
            }

            foreach (StatRewardEntry reward in rewardData.StatRewards)
                _statCompo.IncreaseBaseValue(reward.Stat, reward.Amount);

            OnRewardGranted?.Invoke(rewardData);
            return true;
        }
    }
}
