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
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI descText;
        [SerializeField] private UIViewElement element;
        [SerializeField] private SkillDescriptionStyle descriptionStyle = SkillDescriptionStyle.CP;

        public Enum BindKey => SoulUIProperty.UltimateSkill;

        public void Bind(object v)
        {
            if (v is not SkillDataSO skillData)
            {
                SetEmpty(true);
                return;
            }
            SetEmpty(false);
            nameText.text = skillData.DisplayName;
            descText.text = SkillDesc.GetStyledDescription(skillData, descriptionStyle);
        }

        private void SetEmpty(bool empty)
        {
            if (empty)
            {
                element.gameObject.SetActive(false);
            }
            else
            {
                element.gameObject.SetActive(true);
                element.EffectState(UIStringKeys.EffectKey).Forget();
            }
        }

        public void Initialize()
        {
        }
    }
}
