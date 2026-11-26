using Code.Enemies.Summon;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;

namespace Code.Enemies.Core.Attack.AttackerData.Special.Jeweler
{
    [CreateAssetMenu(fileName = "JewelerRushAttackerDataSO", menuName = "SO/Enemy/Attacker/Special/JewelerRushAttackerDataSO", order = 0)]
    public class JewelerRushAttackerDataSO : CastAttackerDataSO
    {
        [Header("Jewel")]
        public PoolItemSO redJewelItem;
        public EnemySummonDataSO redJewelSummonData;
        public PoolItemSO greenJewelItem;
        public EnemySummonDataSO greenJewelSummonData;
        public float redJewelPercent = 0.75f;
        public Vector3 summonPos;

    }
}