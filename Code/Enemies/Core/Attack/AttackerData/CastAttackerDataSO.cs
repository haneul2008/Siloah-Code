using Code.Combat.Attacks;
using Code.Detectors.Datas;
using UnityEngine;

namespace Code.Enemies.Core.Attack.AttackerData
{
    [CreateAssetMenu(fileName = "CastAttackerDataSO", menuName = "SO/Enemy/Attacker/CastAttackerDataSO", order = 0)]
    public class CastAttackerDataSO : AbstractAttackerDataSO
    {
        [Header("Attack")]
        public AttackDataSO attackData;
        
        [Header("Detect")]
        public DetectorDataSO detectorData;
    }
}