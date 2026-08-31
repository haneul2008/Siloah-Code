using System.Collections.Generic;
using Code.Combat.Attacks;
using Code.Detectors.Datas;
using Code.Statuses;
using UnityEngine;

namespace Code.Combat
{
    public abstract class BaseCombatDataSO : ScriptableObject
    {
        public DetectorDataSO damageCasterData;
        public AttackDataSO attackData;
        public List<StatusPayLoad> statusPayLoads;
    }
}