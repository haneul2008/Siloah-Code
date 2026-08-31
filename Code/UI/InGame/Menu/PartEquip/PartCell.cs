using Code.Parts;
using Code.UI.InGame.Models;
using TMPro;
using UnityEngine;

namespace Code.UI.InGame.Menu.PartEquip
{
    public class PartCell : ItemCell<PartDataSO>
    {
        [SerializeField] private TextMeshProUGUI equipType;
        [SerializeField] private string godEquipText;
        [SerializeField] private string devilEquipText;


        public void SetType(PartUIProperty type = PartUIProperty.None)
        {
            equipType.text = type == PartUIProperty.GodParts ? godEquipText : devilEquipText;
        }
    }
}