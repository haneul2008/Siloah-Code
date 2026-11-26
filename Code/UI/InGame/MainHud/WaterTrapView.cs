using System;
using Code.UI.InGame.Models;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.InGame.MainHud
{
    public class WaterTrapView : ViewBase
    {
        [SerializeField] private Image image;
        [SerializeField] private Sprite[] trapSprites;
        
        protected override void HandleBinding(Enum key, object value)
        {
            base.HandleBinding(key, value);
            if (!Equals(key, SoulUIProperty.WaterTrapSkill)) return;
            
            int idx = (int)value;

            image.enabled = IsIndexInRange(idx);
            
            if(IsIndexInRange(idx) == false) return;
            
            image.sprite = trapSprites[idx];
        }
        
        private bool IsIndexInRange(int idx) => idx >= 0 && idx < trapSprites.Length;
    }
}