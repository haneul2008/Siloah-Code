using System;
using Code.Souls.Core;
using Code.UI.InGame.Models;
using Code.UI.InGame.SkillItems;
using Code.UI.Interface;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace Code.UI.InGame.Menu.SoulEquip
{
    public class SoulSummary : MonoBehaviour
    {
        [SerializeField] private UIViewElement element;
        [SerializeField] private SoulType targetType;
        [SerializeField] private TextMeshProUGUI soulName;
        [SerializeField] private SkillDisplayList skillList;
        public void SetSoul(SoulDataSO soul)
        {
            if(soul == null)
            {
                element.AddState(UIStringKeys.HideKey).Forget();
                return;
            }
            if (!Equals(soul.soulType, targetType)) return;

            soulName.text = soul.DisplayName;
            skillList.SetSoul(soul);
            element.RemoveState(UIStringKeys.HideKey).Forget();
        }
    }
}