using Code.Combat.Attacks;
using Code.Detectors.Datas;
using UnityEngine;

namespace Code.Enemies.Summon.Bee
{
    [CreateAssetMenu(fileName = "BeeSummonDataSO", menuName = "SO/Enemy/Summon/BeeSummonDataSO", order = 0)]
    public class BeeSummonDataSO : EnemySummonDataSO
    {
        public float spawnMoveY;
        public float zRandomOffset = 0.35f;
        public float spawnDuration;
        public float lifeTime = 5f;
        public float moveSpeed;
        public AttackDataSO attackData;
        public DetectorDataSO detectorData;
    }
}