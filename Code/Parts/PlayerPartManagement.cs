using System.Collections.Generic;
using Code.Modules;
using EventSystem;
using UnityEngine;

namespace Code.Parts
{
    public class PlayerPartManagement : MonoBehaviour, IModule, IAfterInitModule
    {
        [SerializeField] private GameEventChannelSO skillChannel;
        
        private readonly Dictionary<string, PartDataSO> skillPartDataDict = new();
        
        //디버그용
        private List<PartDataSO> _partDataList;
        public int PartCount => skillPartDataDict.Count;
        public bool HasPart => skillPartDataDict.Count > 0;
        
        public void Initialize(ModuleOwner owner)
        {
            _partDataList = new List<PartDataSO>();
        }
        
        public void AfterInitialize()
        {
            skillChannel.AddListener<PlayerRemoveEquipPartEvent>(HandleSkillPartEquip);
            skillChannel.AddListener<PlayerEquipPartEvent>(HandleSkillPartUnequip);
        }

        private void OnDestroy()
        {
            skillChannel.RemoveListener<PlayerRemoveEquipPartEvent>(HandleSkillPartEquip);
            skillChannel.RemoveListener<PlayerEquipPartEvent>(HandleSkillPartUnequip);
        }
        
        private void HandleSkillPartEquip(PlayerRemoveEquipPartEvent evt)
        {
            //evt.targetSkillData
        }
        
        private void HandleSkillPartUnequip(PlayerEquipPartEvent evt)
        {
            //evt.targetSkillData
        }
        
        /*public void EquipSkillPart(PartDataSO partData)
        {
            skillData.majorDamageStat.AddModifier(this, partData.statUpgradeData.UpgradeValue);
        }

        public void UnequipSkillPart(StatUpgradeDataSO upgradeData)
        {
            _upgradeCountDict.Remove(upgradeData);
            stat.RemoveModifier(upgradeData.TargetStat, upgradeData);
        }*/
    }
}