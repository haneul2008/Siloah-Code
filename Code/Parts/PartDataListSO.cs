using System.Collections.Generic;
using UnityEngine;

namespace Code.Parts
{
    [CreateAssetMenu(fileName = "PartData ListData", menuName = "SO/SkillPart/DataList", order = 0)]
    public class PartDataListSO : ScriptableObject
    {
        public List<PartDataSO> values;

        public float GetAllWeight()
        {
            int total = 0;
            
            foreach (var value in values)
                total += value.weight;

            return total;
        }
    }
}