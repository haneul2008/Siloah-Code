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
        [SerializeField] private GameEventChannelSO skillChannel;
        [SerializeField] private Image[] soulIcon;
        [SerializeField] private UIViewElement[] elements;
        [SerializeField] private GameObject subIcon;
        [SerializeField] private ManaPointBars manaPointBars;
        [SerializeField] private GameObject powerManaBar;

        private Dictionary<SoulType, EquippedSoulUIData> _soulDatas;

        private bool _subIconActive;
        private SoulType _activeSoulType;
        private int _soulSwapVersion;
        
        public Action<bool> OnNeedToShow;
        public Action UpdateSoulSwap;

        public Enum BindKey => SoulUIProperty.CurrentSoulSlot;

        public void Initialize()
        {
            skillChannel.AddListener<PlayerSoulChangeEvent>(HandleSoulSwap);
        }

        private void OnDestroy()
        {
            _soulSwapVersion++;
            skillChannel.RemoveListener<PlayerSoulChangeEvent>(HandleSoulSwap);
        }

        private void HandleSoulSwap(PlayerSoulChangeEvent obj)
        {
            var targetSoulType = obj.targetSoul.soulType;
            _activeSoulType = targetSoulType;
            if (!_subIconActive) return;
            if (_soulDatas == null) return;

            Sprite inactiveSoul;
            Sprite activeSoul;

            if (targetSoulType == SoulType.GOD)
            {
                inactiveSoul = _soulDatas[SoulType.DEVIL].TargetSoul.Icon;
                activeSoul = _soulDatas[SoulType.GOD].TargetSoul.Icon;
            }
            else
            {
                inactiveSoul = _soulDatas[SoulType.GOD].TargetSoul.Icon;
                activeSoul = _soulDatas[SoulType.DEVIL].TargetSoul.Icon;
            }

            var version = ++_soulSwapVersion;

            // Commit the new logical layout immediately. A previous animation may still be running.
            manaPointBars.SetMainMana(targetSoulType);
            soulIcon[0].sprite = activeSoul;
            soulIcon[1].sprite = inactiveSoul;
            UpdateSoulSwap?.Invoke();

            RestartSoulSwapAnimation(version).Forget();
        }

        private async UniTask RestartSoulSwapAnimation(int version)
        {
            // Removing the state cancels any style animation currently applied by the old swap.
            await UniTask.WhenAll(elements[0].RemoveState(UIStringKeys.EffectKey),
                elements[1].RemoveState(UIStringKeys.EffectKey));
            if (version != _soulSwapVersion) return;

            await UniTask.WhenAll(elements[0].AddState(UIStringKeys.EffectKey),
                elements[1].AddState(UIStringKeys.EffectKey));
            if (version != _soulSwapVersion) return;

            await UniTask.WhenAll(elements[0].RemoveState(UIStringKeys.EffectKey),
                elements[1].RemoveState(UIStringKeys.EffectKey));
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
                if (doesGodExist) god.IsMain = true;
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

            manaPointBars.SetMainMana(_activeSoulType);
            UpdateSoulSwap?.Invoke();
            OnNeedToShow.Invoke(true);
        }

        private void SetSubIconActive(bool v)
        {
            subIcon.SetActive(v);
            _subIconActive = v;
            powerManaBar.SetActive(v);
        }

        private void SetEmpty()
        {
            SetSubIconActive(false);
            OnNeedToShow.Invoke(false);
        }
    }
}
