using UnityEngine;

namespace Code.RewardSystem.Datas
{
    [CreateAssetMenu(fileName = "FILENAME", menuName = "MENUNAME", order = 0)]
    public class PartRewardDataSO : RewardDataSO
    {
        [Header("Data")] 
        public int minManaCost;
        public int maxManaCost;
        
        public float GetManaReward()
        {
            return Random.Range(minManaCost, maxManaCost);
        }
    }
}