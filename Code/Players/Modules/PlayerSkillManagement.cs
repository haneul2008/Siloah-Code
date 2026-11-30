using DependencyInjection.Runtime;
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
        [Inject] private Injector _injector;

        [Inject] private ComboManager _comboManager;

        public UnityEvent<int> OnUseSkillEvent;
        public UnityEvent OnEndSkillEvent;
        public UnityEvent<SkillUseFailType> OnSkillUseFailEvent;
        public UnityEvent OnSkillCooldownCompletedEvent;

        public event Action<SkillDataSO> OnEquipSkillChangedEvent;

        [SerializeField] private GameEventChannelSO skillChannel;
        [Inject] private SkillManagerSO skillManager;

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
            foreach (var pair in _skillDict)
            {
                ISkillLogic skill = pair.Value;

                if (skill is ICooldownable cooldownable)
                    cooldownable.OnCoolDownCompleteEvent -= HandleSkillCooldownComplete;

                if (skill is not Skill && !_equipSkillDict.ContainsValue(pair.Key)) continue;

                if(skill is IEquippable equippable)
                    equippable.UnEquip(_owner);
            }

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
                if (evt.isSwitch)
                    SwitchSkill(skillKeyData.keyType, skillKeyData.skillData);
                else
                    ChangeEquipSkill(skillKeyData.keyType, skillKeyData.skillData);
            }
        }

        private void Update()
        {
            foreach (var pair in _skillDict)
            {
                ISkillLogic logic = pair.Value;
                if (logic is not Skill && !_equipSkillDict.ContainsValue(pair.Key)) continue;

                Debug.Assert(logic != null, $"not found logic : {pair.Key}");
                logic.UpdateSkill();
            }
        }

        public void SetCurrentSkill(Skill skill) => CurrentUseActiveSkill = skill;

        public bool CanUseCurrentSkill() => CurrentUseActiveSkill != null && CurrentUseActiveSkill.CanUseSkill(out _);

        public bool TryUseSkill(Skill skill)
        {
            if (!skill.CanUseSkill(out SkillUseFailType failType))
            {
                OnSkillUseFailEvent?.Invoke(failType);
                return false;
            }

            int comboCount = _comboManager.ComboCount;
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
                Debug.LogWarning($"{keyType} is not a SkillLogic");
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

            skillLogic = skillManager.GetLogic(skillData, _injector);
            if (skillLogic is Skill skill && skillData is ActiveSkillDataSO activeData)
                skill.ConfigureRuleInjection(activeData, _injector);

            skillLogic.InitializeSkill(_owner, skillData);
            _skillDict.TryAdd(skillData, skillLogic);

            return skillLogic;
        }

        public void ChangeEquipSkill(SkillKeyType keyType, SkillDataSO changeSkill)
            => ChangeSkill(keyType, changeSkill, false);

        public void SwitchSkill(SkillKeyType keyType, SkillDataSO changeSkill)
            => ChangeSkill(keyType, changeSkill, true);

        private void ChangeSkill(SkillKeyType keyType, SkillDataSO changeSkill, bool isSwitch)
        {
            if (isSwitch && _equipSkillDict.TryGetValue(keyType, out SkillDataSO currentSkill)
                && currentSkill == changeSkill)
            {
                OnEquipSkillChangedEvent?.Invoke(changeSkill);
                return;
            }

            ISkillLogic oldSkillLogic = GetEquipSkill(keyType);

            if (isSwitch)
            {
                if (oldSkillLogic is ISwitchable oldSwitchable)
                    oldSwitchable.Switch(false);
            }
            else if (oldSkillLogic is IEquippable oldEquippable)
                oldEquippable.UnEquip(_owner);

            if (oldSkillLogic is ICooldownable oldCooldownable)
                oldCooldownable.OnCoolDownCompleteEvent -= HandleSkillCooldownComplete;

            if(!_equipSkillDict.TryAdd(keyType, changeSkill))
                _equipSkillDict[keyType] = changeSkill;

            ISkillLogic newSkillLogic = GetEquipSkill(keyType);

            if (isSwitch)
            {
                if (newSkillLogic is ISwitchable newSwitchable)
                    newSwitchable.Switch(true);
            }
            else if (newSkillLogic is IEquippable newEquippable)
                newEquippable.Equip(_owner);

            if (newSkillLogic is ICooldownable newCooldownable)
                newCooldownable.OnCoolDownCompleteEvent += HandleSkillCooldownComplete;

            OnEquipSkillChangedEvent?.Invoke(changeSkill);
        }

        private bool TryGetSkill(SkillDataSO skillData, out ISkillLogic skillLogic)
            => _skillDict.TryGetValue(skillData, out skillLogic) && skillLogic != null;

        private void HandleSkillEnd(Skill skill)
        {
            OnEndSkillEvent?.Invoke();
            skill?.OnSkillEndEvent.RemoveListener(HandleSkillEnd);
        }

        private void HandleSkillCooldownComplete()
        {
            OnSkillCooldownCompletedEvent?.Invoke();
        }
    }
}
