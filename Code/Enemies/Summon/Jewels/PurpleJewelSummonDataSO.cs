using Ami.BroAudio;
using Feedbacks.Contexts;
using UnityEngine;

namespace Code.Enemies.Summon.Jewels
{
    [CreateAssetMenu(fileName = "PurpleJewelSummonDataSO", menuName = "SO/Enemy/Summon/Jewel/PurpleJewelSummonDataSO", order = 0)]
    public class PurpleJewelSummonDataSO : EnemySummonDataSO
    {
        [Header("Impulse")]
        public ImpulseFeedbackDataSO impulseData;
        
        [Header("Sound")]
        public SoundID soundId;

        [Header("ETC")] 
        public Vector3 crystalSpawnPos;
    }
}