namespace Code.UI.InGame.Menu.SoulEquip
{
    public enum SoulEquipSectionType
    {
        SoulList,
        SoulDesc
    }
    public class SoulEquipSectionGroup : UISectionGroup<SoulEquipSectionType>
    {
        public void SetDefaultSection()
        {
            SetSection(SoulEquipSectionType.SoulList);
        }
    }
}