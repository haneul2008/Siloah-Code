using System;
using System.Globalization;
using Code.Skills.Core;
using Code.UI.InGame.Models;
using Code.UI.Interface;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Input;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.InGame.MainHud.Vital
{
    public class SkillTimer : MonoBehaviour, IUIBindable
    {
        private const float CooldownRefreshInterval = 0.1f;

        // [SerializeField] private Image icon;
        [SerializeField] private Image timerImage;
        [SerializeField] private TextMeshProUGUI timerText;
        [SerializeField] private UIViewElement manaElement;
        [SerializeField] private UIViewElement manaLackElement;
        [SerializeField] private PlayerInputSO inptuSO;
        [SerializeField] private SoulUIProperty bindKey;
        [SerializeField] private float textDelay = 0.75f;

        private Tweener _textTweener;
        private int _manaLackHideVersion;
        private bool _isManaLackMessageVisible;

        private bool _isActive;
        private SkillUseFailType _failType;
        private float _cooldownRefreshTimer;

        private Skill _targetData;
        private Skill _nextSkill;
        public Enum BindKey => bindKey;

        public void Bind(object v)
        {
            if (v is not Skill value)
            {
                return;
            }

            // Debug.Log("Set next skill");
            _nextSkill = value;
        }

        public void Initialize()
        {
            if (bindKey == SoulUIProperty.CurrentActiveSkill)
                inptuSO.OnActiveSkillPressed += HandleSkillPressed;
            else if (bindKey == SoulUIProperty.CurrentActiveUltimateSkill)
                inptuSO.OnUltimateSkillPressed += HandleSkillPressed;
        }

        private void OnDestroy()
        {
            inptuSO.OnActiveSkillPressed -= HandleSkillPressed;
            inptuSO.OnUltimateSkillPressed += HandleSkillPressed;
            _manaLackHideVersion++;
        }

        private async void HandleSkillPressed(bool obj)
        {
            if (!obj) return;

            if (_targetData != null && !_targetData.CanUseSkill(out SkillUseFailType failType))
            {
                if ((failType & SkillUseFailType.IN_USE) <= 0 && (failType & SkillUseFailType.MANA) > 0)
                {
                    bool showManaLack = (((failType & SkillUseFailType.COOLDOWN) <= 0) && manaLackElement);
                    // Debug.Log($"Show Mana Lack : {showManaLack}");
                    if (showManaLack)
                    {
                        if (!_isManaLackMessageVisible)
                        {
                            _isManaLackMessageVisible = true;
                            manaLackElement.AddState(UIStringKeys.ShowKey).Forget();
                        }

                        HideManaLackMessageAfterDelay(++_manaLackHideVersion).Forget();
                        // timerText.text = "";
                    }

                    await manaElement.PlayEffect(UIStringKeys.EffectKey);
                }
            }
        }

        private async UniTask HideManaLackMessageAfterDelay(int version)
        {
            await UniTask.WaitForSeconds(textDelay);

            if (version != _manaLackHideVersion || !this || !_isManaLackMessageVisible) return;

            _isManaLackMessageVisible = false;
            manaLackElement.RemoveState(UIStringKeys.ShowKey).Forget();
        }

        private void LateUpdate()
        {
            if (_targetData == null) return;

            _cooldownRefreshTimer += Time.deltaTime;
            if (_cooldownRefreshTimer < CooldownRefreshInterval) return;

            _cooldownRefreshTimer %= CooldownRefreshInterval;

            _targetData.CanUseSkill(out var failType);

            SetCoolTime(_targetData.Cooldown, _targetData.CooldownTimer);

            if (failType == _failType) return;
            _failType = failType;

            if ((failType & (SkillUseFailType.COOLDOWN | SkillUseFailType.MANA)) > 0)
            {
                _isActive = true;
                manaElement.AddState(UIStringKeys.InactiveKey).Forget();
                if ((failType & SkillUseFailType.COOLDOWN) <= 0)
                {
                    timerImage.fillAmount = 1f;
                }
            }
            else if (_isActive)
            {
                _isActive = false;
                manaElement.RemoveState(UIStringKeys.InactiveKey).Forget();
                // manaElement.PlayEffect(UIStringKeys.EffectSizeKey, true).Forget();
            }
        }

        public async void UpdateSkill()
        {
            // Debug.Log("update skill");
            if (_nextSkill == null || _targetData == _nextSkill)
            {
                await UniTask.NextFrame();
                if (_nextSkill == null || _targetData == _nextSkill)
                    return;
            }

            _manaLackHideVersion++;
            if (_isManaLackMessageVisible)
            {
                _isManaLackMessageVisible = false;
                manaLackElement.RemoveState(UIStringKeys.ShowKey).Forget();
            }

            _targetData = _nextSkill;
            _nextSkill = null;
            // icon.sprite = skill.SkillData.Icon;
        }

        private void SetCoolTime(float coolTime, float timer)
        {
            if (timer <= 0f)
            {
                timerText.text = "";
                return;
            }

            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                timerImage.fillAmount = 0f;
            }
            else
            {
                timerImage.fillAmount = timer / coolTime;
                timerText.text = timer.ToString("F1", CultureInfo.InvariantCulture);
            }
        }
    }
}