using System.Collections.Generic;
using System.Linq;
using Code.Collectibles.Inventories;
using Code.Players;
using Code.Players.Modules;
using Code.Skills.Core;
using Code.Souls.Core;
using Cysharp.Threading.Tasks;
using EventSystem;
using GondrLib.Dependencies;
using UnityEngine;
using UnityEngine.Events;

// using Code.Skills;

namespace Code.UI.InGame.Models
{
    public enum SoulUIProperty
    {
        SoulList,
        FocusedSoul,
        ChosenSoulItem,
        CurrentSoulSlot,
        UltimateSkill,
        CurrentActiveSkill
    }

    public class EquippedSoulUIData
    {
        public SoulDataSO TargetSoul;
        public bool IsMain;

        public EquippedSoulUIData(SoulDataSO targetSoul, bool isMain)
        {
            TargetSoul = targetSoul;
            IsMain = isMain;
        }
    }

    public class SoulModel : ModelBase
    {
        public UnityEvent OnEquipSoul;
        public UnityEvent OnCombinationChange;

        [SerializeField] private GameEventChannelSO skillChannel;
#if UNITY_EDITOR
        [Header("Debug")] [SerializeField] private bool startWithAllSouls;
#endif
        [Inject] private SoulInventory _soulInventory;
        [Inject] private Player _player;

        #region Properties

        public List<SoulDataSO> SoulDatas
        {
            get => GetProperty<List<SoulDataSO>>(SoulUIProperty.SoulList);
            set => SetProperty(SoulUIProperty.SoulList, value);
        }

        public SoulDataSO FocusedSoul
        {
            get => GetProperty<SoulDataSO>(SoulUIProperty.FocusedSoul);
            set => SetProperty(SoulUIProperty.FocusedSoul, value, true);
        }

        public SoulDataSO ChosenSoul
        {
            get => GetProperty<SoulDataSO>(SoulUIProperty.ChosenSoulItem);
            set => SetProperty(SoulUIProperty.ChosenSoulItem, value);
        }

        public Dictionary<SoulType, EquippedSoulUIData> CurrentSoulSlot
        {
            get => GetProperty<Dictionary<SoulType, EquippedSoulUIData>>(SoulUIProperty.CurrentSoulSlot);
            set => SetProperty(SoulUIProperty.CurrentSoulSlot, value, true);
        }

        public SkillDataSO UltimateSkill
        {
            get => GetProperty<SkillDataSO>(SoulUIProperty.UltimateSkill);
            set => SetProperty(SoulUIProperty.UltimateSkill, value);
        }

        public Skill CurrentActiveSkill
        {
            get => GetProperty<Skill>(SoulUIProperty.CurrentActiveSkill);
            set => SetProperty(SoulUIProperty.CurrentActiveSkill, value);
        }

        #endregion

        private EquippedSoulUIData _prevMain;

        private PlayerSoulManagement _soulManagement;
        private PlayerSkillManagement _skillManagement;


        protected override async void Initialize()
        {
            base.Initialize();
            FocusedSoul = null;
            ChosenSoul = null;
            UltimateSkill = null;
            CurrentActiveSkill = null;
            SoulDatas = new List<SoulDataSO>();
            CurrentSoulSlot = new Dictionary<SoulType, EquippedSoulUIData>();

            skillChannel.AddListener<PlayerSoulChangeEvent>(HandleSoulSwap);

            if (_player != null)
            {
                await UniTask.WaitForEndOfFrame();
                _soulManagement = _player.GetModule<PlayerSoulManagement>();
                if (_soulManagement == null)
                {
                    Debug.LogError("[SoulModel] Can't find PlayerSoulManagement module");
                    return;
                }

                _soulManagement.OnActiveSoulChangedEvent.AddListener(HandleActiveSoulChanged);

                var godSlot = _soulManagement.GetEquipSoul(SoulType.GOD);
                var devilSlot = _soulManagement.GetEquipSoul(SoulType.DEVIL);
                if (godSlot != null)
                    CurrentSoulSlot[SoulType.GOD] = new EquippedSoulUIData(godSlot, false);
                if (devilSlot != null)
                    CurrentSoulSlot[SoulType.DEVIL] = new EquippedSoulUIData(devilSlot, false);
                if (godSlot != null && devilSlot != null)
                    UpdateUltimateSkill(false);

                _skillManagement = _player.GetModule<PlayerSkillManagement>();
                if (_skillManagement == null)
                {
                    Debug.LogError("[SoulModel] Can't find PlayerSkillManagement module");
                    return;
                }

                CurrentActiveSkill = _skillManagement.GetEquipSkill<Skill>(SkillKeyType.ACTIVE_SKILL);
                _skillManagement.OnEquipSkillChangeEvent += HandleEquipSkillChanged;
                if (_soulManagement.CurrentActiveSoul != null)
                {
                    var activeType = _soulManagement.CurrentActiveSoul.soulType;
                    if (CurrentSoulSlot.TryGetValue(activeType, out var res))
                    {
                        res.IsMain = true;
                        _prevMain = res;
                    }
                }
            }

            _soulInventory.OnGetSoulEvent += HandleGetSoul;

            await UniTask.WaitForEndOfFrame();
            SoulDatas = _soulInventory.Items.ToList();
#if UNITY_EDITOR
            if (!startWithAllSouls)
#endif
            {
                SoulDatas = SoulDatas.FindAll(x => _soulInventory.IsActive(x));
            }
        }


        private void HandleEquipSkillChanged(SkillDataSO obj)
        {
            if (_skillManagement == null) return;
            CurrentActiveSkill = _skillManagement.GetEquipSkill<Skill>(SkillKeyType.ACTIVE_SKILL);
        }

        private void HandleSoulSwap(PlayerSoulChangeEvent obj)
        {
            if (_prevMain != null) _prevMain.IsMain = false;
            if (CurrentSoulSlot.TryGetValue(obj.targetSoul.soulType, out var soul))
            {
                soul.IsMain = true;
                _prevMain = soul;
            }
        }

        private void HandleActiveSoulChanged()
        {
            UpdateUltimateSkill();
        }

        private void UpdateUltimateSkill(bool notifyChange = true)
        {
            SkillDataSO nextUltimateSkill = null;

            if (!CurrentSoulSlot.TryGetValue(SoulType.GOD, out var god) || god == null)
            {
                SetUltimateSkill(nextUltimateSkill, notifyChange);
                return;
            }

            if (!CurrentSoulSlot.TryGetValue(SoulType.DEVIL, out var devil) || devil == null)
            {
                SetUltimateSkill(nextUltimateSkill, notifyChange);
                return;
            }

            nextUltimateSkill = _soulManagement.CurrentUltimateSkill;
            SetUltimateSkill(nextUltimateSkill, notifyChange);
        }

        private void SetUltimateSkill(SkillDataSO nextUltimateSkill, bool notifyChange)
        {
            if (UltimateSkill == nextUltimateSkill)
                return;

            UltimateSkill = nextUltimateSkill;

            if (notifyChange)
                OnCombinationChange?.Invoke();
        }


        private void OnDestroy()
        {
            _soulInventory.OnGetSoulEvent -= HandleGetSoul;
            _soulManagement.OnActiveSoulChangedEvent.RemoveListener(HandleActiveSoulChanged);
            _skillManagement.OnEquipSkillChangeEvent -= HandleEquipSkillChanged;
        }

        private void HandleGetSoul(SoulDataSO obj)
        {
            if (SoulDatas == null)
            {
                SoulDatas = new List<SoulDataSO>();
            }

            MutateProperty<List<SoulDataSO>>(SoulUIProperty.SoulList, souls => souls.Add(obj));
        }

        public void Equip(SoulDataSO soul)
        {
            if (soul == null)
            {
                SetEmpty();
                return;
            }

            ChosenSoul = null;

            if (CurrentSoulSlot == null)
            {
                CurrentSoulSlot = new Dictionary<SoulType, EquippedSoulUIData>();
            }

            MutateProperty<Dictionary<SoulType, EquippedSoulUIData>>(SoulUIProperty.CurrentSoulSlot,
                slots =>
                {
                    if (slots.TryGetValue(soul.soulType, out var res))
                    {
                        res.TargetSoul = soul;
                    }
                    else
                        slots[soul.soulType] = new EquippedSoulUIData(soul, false);
                });
            skillChannel.RaiseEvent(SkillEvents.PlayerSoulEquipEvent.Initializer(soul.soulType, soul));
            OnEquipSoul?.Invoke();
        }

        private void SetEmpty()
        {
            //TODO: 빈칸 0_0
        }
    }
}
