using System.Collections.Generic;
using System.Linq;
using Code.Modules;
using Code.Skills.Core;
using Code.Souls.Core;
using EventSystem;
using UnityEngine;

namespace Code.Players.Modules
{
    public class DashSkillSelector : MonoBehaviour, IModule, IAfterInitModule
    {
        [SerializeField] private GameEventChannelSO skillChannel;
        [SerializeField] private SkillDataSO defaultDashData;
        [SerializeField] private List<SkillDataSO> dashSkillDataList;

        private PlayerSkillManagement _skillManagement;
        private Dictionary<SoulType, SkillDataSO> _dashTypeDict;

        public void Initialize(ModuleOwner owner)
        {
            _dashTypeDict = dashSkillDataList.ToDictionary(data => data.soulType);
            _dashTypeDict.Add(SoulType.NONE, defaultDashData);

            _skillManagement = owner.GetModule<PlayerSkillManagement>();
            Debug.Assert(_skillManagement != null, "skillManagement is not found");
        }

        public void AfterInitialize()
        {
            //skillChannel.AddListener<PlayerSoulChangeEvent>(HandleSoulChange);
            
            _skillManagement.ChangeEquipSkill(
                SkillKeyType.DASH, GetDashAsType(SoulType.NONE)
            );
        }

        private void OnDestroy()
        {
            //skillChannel.RemoveListener<PlayerSoulChangeEvent>(HandleSoulChange);
        }

        private void HandleSoulChange(PlayerSoulChangeEvent evt)
        {
            _skillManagement.ChangeEquipSkill(
                SkillKeyType.DASH, GetDashAsType(evt.targetSoul.soulType)
            );
        }

        public SkillDataSO GetDashAsType(SoulType type)
        {
            return _dashTypeDict.GetValueOrDefault(type);
        }
    }
}