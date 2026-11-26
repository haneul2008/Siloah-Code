using System.Collections.Generic;
using Code.Combat.Attacks;
using Code.Detectors.Datas;
using Code.Entities.StatSystem;
using Code.Statuses;
using UnityEngine;

namespace Code.Combat
{
    public abstract class BaseCombatDataSO : ScriptableObject
    {
        public StatSO majorStat;
        public DetectorDataSO damageCasterData;
        public AttackDataSO attackData;
        public Color signatureColor;
        public List<StatusPayLoad> statusPayLoads;
        public bool canStackCombo;
    }
}
