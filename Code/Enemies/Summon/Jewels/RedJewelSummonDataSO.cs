using Ami.BroAudio;
using Code.Combat.Attacks;
using Code.Detectors.Datas;
using Feedbacks.Contexts;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;

namespace Code.Enemies.Summon.Jewels
{
    [CreateAssetMenu(fileName = "RedJewelSummonDataSO", menuName = "SO/Enemy/Summon/Jewel/RedJewelSummonDataSO", order = 0)]
    public class RedJewelSummonDataSO : EnemySummonDataSO
    {
        [Header("Attack")]
        public AttackDataSO attackData;
        
        [Header("Detect")]
        public DetectorDataSO detectorData;
        
        [Header("Impulse")]
        public ImpulseFeedbackDataSO impulseData;
        
        [Header("Effect")]
        public PoolItemSO effectPoolItem;
        public Vector3 effectPosition;
        
        [Header("Sound")]
        public SoundID soundId;

        [Header("ETC")] 
        public float landingOffset = 1.0f;
        public float yPos;
        public Vector3 centerPos;
    }
}