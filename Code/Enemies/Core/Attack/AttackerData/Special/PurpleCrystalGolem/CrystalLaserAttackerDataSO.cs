using Code.Combat.Attacks;
using Code.Detectors.Datas;
using Code.Enemies.Core.Attack.AttackerData;
using UnityEngine;

namespace Assets.Code.Enemies.Core.Attack.AttackerData.Special.PurpleCrystalGolem
{
    [CreateAssetMenu(fileName = "Crystal laser attack data", menuName = "SO/Enemy/Attacker/Special/CrystalLaserAttackerData", order = 0)]
    public class CrystalLaserAttackerDataSO : AbstractAttackerDataSO
    {
        public DetectorDataSO casterData;
        public AttackDataSO attackData;
    }
}