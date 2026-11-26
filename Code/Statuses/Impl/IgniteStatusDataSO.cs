using Code.Combat.Attacks;
using Code.Entities.StatSystem;
using EventSystem;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;

namespace Code.Statuses.Impl
{
    [CreateAssetMenu(fileName = "Ignite status data", menuName = "SO/Status/IgniteStatusData", order = 0)]
    public class IgniteStatusDataSO : StatusDataSO
    {
        public StatSO majorStat;
        public PoolItemSO explosionItem;
        public AttackDataSO attackData;
        public Color signatureColor;
        public GameEventChannelSO statusChannel;
        public float duration;
        public int targetHit;
    }
}
