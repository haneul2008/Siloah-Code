using Ami.BroAudio;
using Code.Enemies.Core;
using Feedbacks.Contexts;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;

namespace Code.Enemies.Summon.Jewels
{
    [CreateAssetMenu(fileName = "GreenJewelSummonDataSO", menuName = "SO/Enemy/Summon/Jewel/GreenJewelSummonDataSO", order = 0)]
    public class GreenJewelSummonDataSO : EnemySummonDataSO
    {
        [Header("Impulse")]
        public ImpulseFeedbackDataSO impulseData;
        
        [Header("Effect")]
        public PoolItemSO effectPoolItem;
        public Vector3 effectPosition;
        
        [Header("Sound")]
        public SoundID soundId;
        
        [Header("ETC")]
        public EnemyDataSO jewelEnemyData;
        public Vector3 centerPos;
        public float landingOffset;
        public float yPos;
    }
}