using Code.Combat.Attacks;
using Code.Detectors.Datas;
using Code.Enemies.Core.Attack.AttackerData;
using UnityEngine;

namespace Assets.Code.Enemies.Core.Attack.AttackerData.Special.Turtle
{
    [CreateAssetMenu(fileName = "Turtle shell attacker data", menuName = "SO/Enemy/Attacker/Special/TurtleShellAttackerData", order = 0)]
    public class TurtleShellAttackerDataSO : AbstractAttackerDataSO
    {
        public LayerMask turtleLayer;
        public LayerMask targetLayer;
        
        [Header("Attack")]
        public AttackDataSO attackData;

        [Header("Detect")]
        public DetectorDataSO detectorData;
    }
}