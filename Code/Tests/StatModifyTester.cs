using Code.Entities.StatSystem;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Code.Tests
{
    public class StatModifyTester : MonoBehaviour
    {
        [SerializeField] private EntityStatCompo targetStatCompo;
        [SerializeField] private List<StatPair> targetStats;
        [SerializeField] private bool isOverwrite;

        private void Start() => ModifyStats();

        [ContextMenu("Modify Stats")]
        public void ModifyStats()
        {
            foreach (StatPair statPair in targetStats)
            {
                if (statPair.isMultiplier)
                    targetStatCompo.AddPercentModifier(statPair.stat, this, statPair.value, isOverwrite);
                else
                    targetStatCompo.AddModifier(statPair.stat, this, statPair.value, isOverwrite);
            }
        }

        [ContextMenu("Remove Stats")]
        public void RemoveStats()
        {
            foreach (StatPair statPair in targetStats)
                targetStatCompo.RemoveModifier(statPair.stat, this);
        }
    }
}