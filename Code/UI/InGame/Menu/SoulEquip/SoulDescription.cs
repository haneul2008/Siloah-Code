using Code.Souls.Core;
using Code.UI.InGame.SkillItems;
using Code.UI.Visual;
using UnityEngine;

namespace Code.UI.InGame.Menu.SoulEquip
{
    public class SoulDescription : ItemDesc<SoulDataSO>
    {
        [SerializeField] private SkillDisplayList skillList;
        [SerializeField] private UIViewElement element;
        
        public void SetSoul(SoulDataSO soulData)
        {
            SetInfo(soulData);
            skillList.SetSoul(soulData);
        }
    }
}