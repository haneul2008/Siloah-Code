using System;
using System.Collections.Generic;
using Code.Souls.Core;
using Code.UI.InGame.MainHud.PointBars;
using Code.UI.InGame.Models;
using Code.UI.Interface;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using EventSystem;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.InGame.MainHud.Vital
{
    public class SoulIcons : MonoBehaviour, IUIBindable
    {
        [SerializeField] private GameEventChannelSO uiChannel;
        [SerializeField] private Image[] soulIcon;
        [SerializeField] private UIViewElement[] elements;
        [SerializeField] private GameObject subIcon;
        [SerializeField] private ManaPointBars manaPointBars;
        [SerializeField] private StatPointBar powerManaBar;

        private Dictionary<SoulType, EquippedSoulUIData> _soulDatas;

        private bool _subIconActive;
        private SoulType _activeSoulType;
        public Action<bool> OnNeedToShow;

        public Enum BindKey => SoulUIProperty.CurrentSoulSlot;

        public void Initialize()
        {
            uiChannel.AddListener<PlayerSoulChangeEvent>(HandleSoulSwap);
        }

        private void OnDestroy()
        {
            uiChannel.RemoveListener<PlayerSoulChangeEvent>(HandleSoulSwap);
        }

        private async void HandleSoulSwap(PlayerSoulChangeEvent obj)
        {
            _activeSoulType = obj.targetSoul.soulType;
            if (!_subIconActive) return;
            if (_soulDatas == null) return;
            Sprite inactiveSoul;
            Sprite activeSoul;

            if (obj.targetSoul.soulType == SoulType.GOD)
            {
                inactiveSoul = _soulDatas[SoulType.DEVIL].TargetSoul.Icon;
                activeSoul = _soulDatas[SoulType.GOD].TargetSoul.Icon;
            }
            else
            {
                inactiveSoul = _soulDatas[SoulType.GOD].TargetSoul.Icon;
                activeSoul = _soulDatas[SoulType.DEVIL].TargetSoul.Icon;
            }

            manaPointBars.SetMainMana(_activeSoulType);

            UniTask tasks;
            tasks = AnimateElement(0, activeSoul);
            tasks = UniTask.WhenAll(tasks, AnimateElement(1, inactiveSoul));
            await tasks;
        }

        private async UniTask AnimateElement(int idx, Sprite sprite)
        {
            await elements[idx].AddState(UIStringKeys.EffectKey);
            soulIcon[idx].sprite = sprite;
            await elements[idx].RemoveState(UIStringKeys.EffectKey);
        }

        public void Bind(object v)
        {
            if (v is not Dictionary<SoulType, EquippedSoulUIData> value || value.Count == 0)
            {
                SetEmpty();
                return;
            }

            _soulDatas = value;

            if (value.Count > elements.Length)
            {
                Debug.Log($"[SoulIcons] {value.Count} skills are not supported]");
                return;
            }

            var doesGodExist = value.TryGetValue(SoulType.GOD, out var god) && god != null;
            var doesDevilExist = value.TryGetValue(SoulType.DEVIL, out var devil) && devil != null;

            if (!doesGodExist && !doesDevilExist)
            {
                SetEmpty();
                return;
            }

            SetSubIconActive(doesGodExist == doesDevilExist);
            if (doesDevilExist != doesGodExist)
            {
                if(doesGodExist) god.IsMain = true;
                else devil.IsMain = true;
            }

            if (god != null && god.IsMain) _activeSoulType = SoulType.GOD;
            else if (devil != null && devil.IsMain) _activeSoulType = SoulType.DEVIL;
            
            if (_activeSoulType == SoulType.GOD)
            {
                soulIcon[0].sprite = doesGodExist ? god.TargetSoul.Icon : null;
                soulIcon[1].sprite = doesDevilExist ? devil.TargetSoul.Icon : null;
            }
            else
            {
                soulIcon[0].sprite = doesDevilExist ? devil.TargetSoul.Icon : null;
                soulIcon[1].sprite = doesGodExist ? god.TargetSoul.Icon : null;
            }

            Debug.Log($"Setting main mana to {_activeSoulType}");
            manaPointBars.SetMainMana(_activeSoulType);
            OnNeedToShow.Invoke(true);
        }

        private void SetSubIconActive(bool v)
        {
            subIcon.SetActive(v);
            _subIconActive = v;
            powerManaBar.gameObject.SetActive(v);
        }

        private void SetEmpty()
        {
            SetSubIconActive(false);
            OnNeedToShow.Invoke(false);
        }
    }
}