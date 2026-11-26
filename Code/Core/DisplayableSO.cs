using Code.SaveSystem;
using UnityEngine;
using UnityEngine.Serialization;
using Code.Setting;

namespace Code.Core
{
    public abstract class DisplayableSO : LoadableDataSO, IDisplayable
    {
        [field: SerializeField] public Sprite Icon { get; private set; }
        [field: SerializeField] public string ItemDescID { get; private set; }

        [SerializeField, FormerlySerializedAs("<DisplayName>k__BackingField")]
        private string fallbackDisplayName;
        [SerializeField, TextArea, FormerlySerializedAs("<Description>k__BackingField")]
        private string fallbackDescription;
        public string DisplayName => LocalizationService.Get($"{ItemDescID}_name", fallbackDisplayName);
        public string Description => LocalizationService.Get($"{ItemDescID}_desc", fallbackDescription);
    }
}
