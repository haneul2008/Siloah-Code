using System.Collections.Generic;
using System.Linq;
using Code.Core;
using UnityEngine;

namespace Code.Skills.Core
{
    [CreateAssetMenu(fileName = "SkillManager", menuName = "SO/Skill/SkillManager", order = 0)]
    public class SkillManagerSO : ScriptableObject
    {
        [SerializeField] private SkillDataListSO skillDataList;

        private Dictionary<SkillDataSO, IFactory<ISkillLogic>> _factoryPairs;

        private void OnEnable()
        {
            if(skillDataList == null) return;
            
            _factoryPairs = skillDataList.values.ToDictionary(item => item, item => item.factory);
        }
        
        public ISkillLogic GetLogic(SkillDataSO data)
        {
            if (_factoryPairs.ContainsKey(data) == false)
            {
                Debug.LogError($"Skill data not found : {data}");
                return default;
            }

            ISkillLogic logic = _factoryPairs.GetValueOrDefault(data).GetInstance();
            
            return logic;
        }

        public T GetLogic<T>(SkillDataSO data) where T : ISkillLogic => (T)GetLogic(data);
    }
}