using System;
using System.Collections.Generic;
using Code.Entities.StatSystem;
using Code.RewardSystem.Datas;
using UnityEngine;

namespace Code.Rewards
{
    [Serializable]
    public class StatRewardEntry
    {
        [SerializeField] private StatSO stat;
        [SerializeField, Min(0f)] private float amount;

        public StatSO Stat => stat;
        public float Amount => amount;
    }

    [CreateAssetMenu(fileName = "StatRewardData", menuName = "SO/Reward/Stat Reward", order = 0)]
    public class StatRewardDataSO : RewardDataSO
    {
        [SerializeField] private string displayName;
        [SerializeField] private List<StatRewardEntry> statRewards = new List<StatRewardEntry>();

        public new string DisplayName => displayName;
        public IReadOnlyList<StatRewardEntry> StatRewards => statRewards;
    }
}
