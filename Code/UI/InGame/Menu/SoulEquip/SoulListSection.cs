using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.InGame.Menu.SoulEquip
{
    public class SoulListSection : UISection
    {
        [SerializeField] private SoulCellList soulList;
        public override Selectable FirstSelectable => soulList.DefaultFocus;

        public void RemoveAllNext()
        {
            soulList.RemoveAllNext();
        }
    }
}