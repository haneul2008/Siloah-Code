using System;
using Code.Skills.Core;
using Code.UI.InGame.Models;
using Code.UI.Interface;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.InGame.Menu.SoulEquip
{
    public class UltimateSkillDesc : MonoBehaviour, IUIBindable
    {
        [SerializeField] private Image image;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI descText;
        [SerializeField] private UIViewElement element;

        public Enum BindKey => SoulUIProperty.UltimateSkill;

        public void Bind(object v)
        {
            if (v is not SkillDataSO skillData)
            {
                SetEmpty(true);
                return;
            }
            SetEmpty(false);
            image.sprite = skillData.Icon;
            nameText.text = skillData.DisplayName;
            descText.text = skillData.Description;
        }

        private void SetEmpty(bool empty)
        {
            if (empty)
                element.AddState(UIStringKeys.HideKey).Forget();
            else
            {
                element.RemoveState(UIStringKeys.HideKey).Forget();
                element.EffectState(UIStringKeys.EffectKey).Forget();
            }
        }

        public void Initialize()
        {
        }
    }
}