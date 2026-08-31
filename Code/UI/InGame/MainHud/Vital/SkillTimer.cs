using System;
using System.Globalization;
using Code.Skills.Core;
using Code.UI.InGame.Models;
using Code.UI.Interface;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using Input;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.InGame.MainHud.Vital
{
    public class SkillTimer : MonoBehaviour, IUIBindable
    {
        [SerializeField] private Image icon;
        [SerializeField] private Image timerImage;
        [SerializeField] private TextMeshProUGUI timerText;
        [SerializeField] private UIViewElement element;
        [SerializeField] private UIViewElement manaElement;
        [SerializeField] private PlayerInputSO inptuSO;

        private bool _enabledNow;

        private Skill _targetData;
        public Enum BindKey => SoulUIProperty.CurrentActiveSkill;

        public void Bind(object v)
        {
            if (v is not Skill value)
            {
                element.AddState(UIStringKeys.HideKey).Forget();
                return;
            }

            element.RemoveState(UIStringKeys.HideKey).Forget();

            SetSkill(value);
        }

        public void Initialize()
        {
            inptuSO.OnActiveSkillPressed += HandleSkillPressed;
        }

        private void OnDestroy()
        {
            inptuSO.OnActiveSkillPressed -= HandleSkillPressed;
        }

        private void HandleSkillPressed(bool obj)
        {
            if (_targetData != null && !_targetData.CanUseSkill(out SkillUseFailType failType))
            {
                if ((failType & SkillUseFailType.IN_USE) <= 0 && (failType & SkillUseFailType.MANA) > 0)
                {
                    manaElement.EffectState(UIStringKeys.EffectKey).Forget();
                }
            }
        }

        private void LateUpdate()
        {
            if (_targetData == null) return;
            if (!_targetData.CanUseSkill(out SkillUseFailType failType) && (failType & SkillUseFailType.COOLDOWN) <= 0)
            {
                timerImage.fillAmount = 1;
                timerText.text = "";

                if ((failType & SkillUseFailType.MANA) > 0)
                {
                    element.AddState(UIStringKeys.ShrinkKey).Forget();
                    _enabledNow = false;
                    return;
                }

                if ((failType & SkillUseFailType.IN_USE) > 0)
                {
                    element.RemoveState(UIStringKeys.ShrinkKey).Forget();
                    _enabledNow = false;
                    return;
                }
            }

            SetCoolTime(_targetData.Cooldown, _targetData.CooldownTimer);
        }

        public void SetSkill(Skill skill)
        {
            _targetData = skill;
            icon.sprite = skill.SkillData.Icon;
        }

        private void SetCoolTime(float coolTime, float timer)
        {
            if (timer <= 0f && timerImage.fillAmount <= 0f) return;

            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                element.RemoveState(UIStringKeys.ShrinkKey).Forget();
                if (!_enabledNow)
                {
                    _enabledNow = true;
                    element.EffectState(UIStringKeys.EffectKey).Forget();
                }

                timerImage.fillAmount = 0f;
                timerText.text = "";
            }
            else
            {
                _enabledNow = false;
                timerImage.fillAmount = timer / coolTime;
                timerText.text = timer.ToString("F1", CultureInfo.InvariantCulture);
            }
        }
    }
}