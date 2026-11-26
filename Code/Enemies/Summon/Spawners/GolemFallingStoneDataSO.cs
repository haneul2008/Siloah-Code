using Ami.BroAudio;
using Code.Combat.Attacks;
using Code.Detectors.Datas;
using Code.Enemies.Core;
using Feedbacks.Contexts;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;

namespace Code.Enemies.Summon.Projectiles
{
    [CreateAssetMenu(fileName = "GolemFallingStone", menuName = "SO/Enemy/Summon/Golem/GolemFallingStone", order = 0)]
    public class GolemFallingStoneDataSO : EnemySummonDataSO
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