using Ami.BroAudio;
using Code.Combat.Attacks;
using Code.Detectors.Datas;
using Code.Enemies.Core;
using Feedbacks.Contexts;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;

namespace Code.Enemies.Summon.Projectiles
{
    [CreateAssetMenu(fileName = "StingerSummonDataSO", menuName = "SO/Enemy/Summon/CarnivorousPlant/Stinger", order = 0)]
    public class StingerSummonDataSO : EnemySummonDataSO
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
    }
}