using Code.Parts;
using UnityEngine;

namespace Code.RewardSystem.Datas
{
    [CreateAssetMenu(fileName = "FILENAME", menuName = "MENUNAME", order = 0)]
    public class CoinRewardDataSO : RewardDataSO
    {
        [Header("Data")]
        public PartDataListSO partDataList;
        public PartDataSO GetPartReward()
        {
            float totalWeight = partDataList.GetAllWeight();
            
            float randomValue = Random.Range(0f, totalWeight);

            float accumulatedWeight = 0f;
            foreach (var part in partDataList.values)
            {
                accumulatedWeight += part.weight;
            
                if (randomValue <= accumulatedWeight)
                {
                    return part;
                }
            }

            return null;
        }
    }
}