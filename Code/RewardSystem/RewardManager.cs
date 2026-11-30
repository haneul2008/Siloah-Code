using Code.Entities;
using Code.Missions;
using Code.RewardSystem.Datas;
using Code.Rewards;
using Code.SaveSystem;
using EventSystem;
using DependencyInjection.Runtime;
using UnityEngine;

namespace Code.RewardSystem
{
    [Provide(typeof(RewardManager))]
    public class RewardManager : MonoBehaviour
    {
        [Inject] private SaveManager _saveManager;

        [SerializeField] private GameEventChannelSO rewardChannel;
        [SerializeField] private EntityFinderSO playerFinder;
        [SerializeField] private StageProgressSaveDataSO missionProgressSaveData;

        private void Awake()
        {
            rewardChannel.AddListener<RewardGrantRequestEvent>(HandleRewardRequest);
            missionProgressSaveData.OnDataLoaded += HandleMissionProgressLoaded;
        }

        private void OnDestroy()
        {
            rewardChannel.RemoveListener<RewardGrantRequestEvent>(HandleRewardRequest);
            missionProgressSaveData.OnDataLoaded -= HandleMissionProgressLoaded;
        }

        private void HandleRewardRequest(RewardGrantRequestEvent evt)
        {
            TryGrant(evt.rewardData);
        }

        private void HandleMissionProgressLoaded(StageMissionProgressWrapperData progressData)
        {
            foreach (StageMissionProgressData stageProgress in progressData.stages)
            {
                foreach (MissionProgressData missionProgress in stageProgress.missions)
                {
                    if (missionProgress.isCompleted == false)
                        continue;

                    MissionDataSO missionData = _saveManager.GetAsset<MissionDataSO>(missionProgress.missionId);
                    if (missionData == null)
                    {
                        Debug.LogWarning($"Saved mission asset was not found: {missionProgress.missionId}", this);
                        continue;
                    }

                    TryGrant(missionData.rewardData);
                }
            }
        }

        private bool TryGrant(RewardDataSO rewardData)
        {
            if (rewardData == null || playerFinder.Target == null)
                return false;

            if (rewardData is StatRewardDataSO statRewardData)
            {
                PlayerStatRewardModule rewardModule = playerFinder.Target.GetModule<PlayerStatRewardModule>();
                return rewardModule != null && rewardModule.TryGrant(statRewardData);
            }

            Debug.LogWarning($"Unsupported reward type: {rewardData.GetType().Name}", this);
            return false;
        }
    }
}
