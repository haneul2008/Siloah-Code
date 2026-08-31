using System;
using System.Collections.Generic;
using Code.Combat;
using Code.Contexts.Combats;
using Code.ManaSystem;
using Code.Modules;
using Code.Skills.Core;
using EventSystem;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Players.Modules
{
    public class PlayerSkillManagement : MonoBehaviour, IModule, IAfterInitModule
    {
        public UnityEvent<int> OnUseSkillEvent;
        public UnityEvent OnEndSkillEvent;
        public event Action<SkillDataSO> OnEquipSkillChangeEvent;
        
        [SerializeField] private GameEventChannelSO skillChannel;
        [SerializeField] private SkillManagerSO skillManager;
        
        private ModuleOwner _owner;
        private ManaModule _manaModule;
        private HealthModule _healthModule;
        
        public Skill CurrentUseActiveSkill { get; private set; }

        private Dictionary<SkillKeyType, SkillDataSO> _equipSkillDict;
        private Dictionary<SkillDataSO, ISkillLogic> _skillDict;
        
        public void Initialize(ModuleOwner owner)
        {
            _equipSkillDict = new Dictionary<SkillKeyType, SkillDataSO>();
            _skillDict = new Dictionary<SkillDataSO, ISkillLogic>();
            
            _owner = owner;
            _manaModule = owner.GetModule<ManaModule>();
            _healthModule = owner.GetModule<HealthModule>();
            
            _healthModule.OnHitEvent.AddListener(HandlePlayerHit);
            
            Debug.Assert(_manaModule != null, $"Mana module is not found: {owner.name}");
            Debug.Assert(skillManager != null, $"skill manager is null: {owner.name}");
        }

        public void AfterInitialize()
        {
            for (int i = 0; i < (int)SkillKeyType.SKILL_END; i++)
            {
                _equipSkillDict.Add((SkillKeyType)i, null);
            }
            
            skillChannel.AddListener<PlayerSoulChangeEvent>(HandleSoulEquip);
        }

        private void OnDestroy()
        {
            _healthModule.OnHitEvent.RemoveListener(HandlePlayerHit);
            skillChannel.RemoveListener<PlayerSoulChangeEvent>(HandleSoulEquip);
        }

        private void HandlePlayerHit(IDamageContext arg0, int arg1)
        {
            print($"Current Skill : {CurrentUseActiveSkill}");
            
            if(CurrentUseActiveSkill == null || CurrentUseActiveSkill.SkillData.isCancelOnHit == false) return;
            
            print($"Is Using : {CurrentUseActiveSkill.IsUsing}");
            
            if(CurrentUseActiveSkill.IsUsing == false) return;
            
            CurrentUseActiveSkill.EndImmediately();
        }

        private void HandleSoulEquip(PlayerSoulChangeEvent evt)
        {
            if (evt.targetSoul == null)
            {
#if UNITY_EDITOR
                Debug.LogWarning("Soul data is null");
#endif
                return;
            }
            
            SkillKeyMatchData[] skillKeyMatches = evt.skillKeyMatches ?? evt.targetSoul.skills;
            foreach (var skillKeyData in skillKeyMatches)
            {
                ChangeEquipSkill(skillKeyData.keyType, skillKeyData.skillData);
            }
        }

        private void Update()
        {
            foreach (SkillDataSO skillData in _equipSkillDict.Values)
            {
                if(skillData is null) continue;
                
                ISkillLogic logic = _skillDict[skillData];
                Debug.Assert(logic != null, $"not found logic : {skillData}");
                logic.UpdateSkill();
            }
        }

        public void SetCurrentSkill(Skill skill) => CurrentUseActiveSkill = skill;

        public bool CanUseCurrentSkill() => CurrentUseActiveSkill != null && CurrentUseActiveSkill.CanUseSkill(out _);

        public bool TryUseSkill(Skill skill)
        {
            if (!skill.CanUseSkill(out _)) return false;
            
            int comboCount = ComboManager.Instance.ComboCount;
            bool isSkillUsed = skill.UseSkill();

            if (isSkillUsed)
            {
                OnUseSkillEvent?.Invoke(comboCount);
                skill.OnSkillEndEvent.AddListener(HandleSkillEnd);
            }
            
            return isSkillUsed;
        }
        
        public T GetEquipSkill<T>(SkillKeyType keyType) where T : class, ISkillLogic
        {
            var logic = GetEquipSkill(keyType) as T;
#if UNITY_EDITOR
            if (logic == null)
                Debug.LogWarning($"{typeof(T).Name} is not a SkillLogic");
#endif
            return logic;
        }
        
        public ISkillLogic GetEquipSkill(SkillKeyType keyType)
        {
            if (!_equipSkillDict.TryGetValue(keyType, out var skillData)) return null;
            
            return skillData ? GetSkillLogic(skillData) : null;
        }

        public ISkillLogic GetSkillLogic(SkillDataSO skillData)
        {
            if(TryGetSkill(skillData, out ISkillLogic skillLogic))
                return skillLogic;
            
            skillLogic = skillManager.GetLogic(skillData);
            skillLogic.InitializeSkill(_owner, skillData);
            _skillDict.TryAdd(skillData, skillLogic);
            
            return skillLogic;
        }
        
        public void ChangeEquipSkill(SkillKeyType keyType, SkillDataSO changeSkill)
        {
            if (GetEquipSkill(keyType) is IEquippable oldEquippable)
                oldEquippable.UnEquip(_owner);
            
            if(!_equipSkillDict.TryAdd(keyType, changeSkill))
                _equipSkillDict[keyType] = changeSkill;
            
            if (GetEquipSkill(keyType) is IEquippable newEquippable)
                newEquippable.Equip(_owner);
            
            OnEquipSkillChangeEvent?.Invoke(changeSkill);
        }

        private bool TryGetSkill(SkillDataSO skillData, out ISkillLogic skillLogic)
            => _skillDict.TryGetValue(skillData, out skillLogic) && skillLogic != null;
        
        private void HandleSkillEnd(Skill skill)
        {
            OnEndSkillEvent?.Invoke();
            skill?.OnSkillEndEvent.RemoveListener(HandleSkillEnd);
        }
    }
}
