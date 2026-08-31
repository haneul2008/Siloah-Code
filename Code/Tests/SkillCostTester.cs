using System.Collections.Generic;
using Code.Skills.Core;
using UnityEngine;

namespace Code.Tests
{
    public class SkillCostTester : MonoBehaviour
    {
        [SerializeField] private SkillDataListSO skills;
        [SerializeField] private bool isTestMode;

        private readonly Dictionary<ActiveSkillDataSO, int> _beforeCost = new  Dictionary<ActiveSkillDataSO, int>();

        private void Awake()
        {
            if(isTestMode)
                CostZero();
        }

        [ContextMenu("Cost zero")]
        public void CostZero()
        {
            skills.values.ForEach(x =>
            {
                if (x is ActiveSkillDataSO activeSkillData)
                {
                    _beforeCost[activeSkillData] = activeSkillData.needCostValue;
                    activeSkillData.needCostValue = 0;
                }
            });
        }

        private void OnDestroy()
        {
            foreach (var pair in _beforeCost)
            {
                pair.Key.needCostValue = pair.Value;
            }
        }
    }
}