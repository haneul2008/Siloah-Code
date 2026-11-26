using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Code.UI.InGame.Menu.SoulEquip
{
    public enum SoulEquipSectionType
    {
        God,
        Devil
    }
    public class SoulEquipSectionGroup : UISectionGroup<SoulEquipSectionType>
    {
        [SerializeField] private UIViewElement element;
        public void SetDefaultSection()
        {
            SetSection(SoulEquipSectionType.God);
        }

        protected override void ChangeState(SoulEquipSectionType sectionType)
        {
            if (sectionType == SoulEquipSectionType.Devil)
                element.AddState(UIStringKeys.DevilKey).Forget();
            else
                element.RemoveState(UIStringKeys.DevilKey).Forget();
        }

        protected override void DeactivateCurrentSection(SoulEquipSectionType prevKey)
        {
            base.DeactivateCurrentSection(prevKey);
            if (!_sections.TryGetValue(prevKey, out var section) || section == null) return;
            if (section is not SoulListSection sls) return;
            sls.RemoveAllNext();
        }
    }
}