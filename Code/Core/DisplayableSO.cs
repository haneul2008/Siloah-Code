using Code.SaveSystem;
using Code.Setting;
using GSheetConv.Runtime;
using UnityEngine;
using UnityEngine.Serialization;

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
        private static CSVItemSO _itemDescSheet;
        private static UserSettingSO _userSettingSo;

        public string DisplayName => GetLocalizedValue($"{ItemDescID}_name", fallbackDisplayName);
        public string Description => GetLocalizedValue($"{ItemDescID}_desc", fallbackDescription);

        public static void SetItemDescSheet(CSVItemSO itemDescSheet)
        {
            _itemDescSheet = itemDescSheet;
        }

        public static void SetUserSettingSO(UserSettingSO userSettingSo)
        {
            _userSettingSo = userSettingSo;
        }

        private string GetLocalizedValue(string key, string fallbackValue)
        {
            if (string.IsNullOrWhiteSpace(ItemDescID))
                return fallbackValue ?? string.Empty;

            if (_itemDescSheet == null)
                return fallbackValue ?? string.Empty;

            var localizedValue = _itemDescSheet.GetValue(key, GetCurrentLanguageColumn());
            return string.IsNullOrEmpty(localizedValue)
                ? fallbackValue ?? string.Empty
                : localizedValue.Replace("/", ",");
        }

        private static string GetCurrentLanguageColumn()
        {
            if (_userSettingSo == null)
                return "KO";

            return _userSettingSo.userData.language.ToString().ToUpperInvariant();
        }
    }
}
