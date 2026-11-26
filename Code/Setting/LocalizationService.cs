using GSheetConv.Runtime;

namespace Code.Setting
{
    public static class LocalizationService
    {
        private static CSVItemSO _itemDescSheet;
        private static UserSettingSO _userSettingSo;

        public static LanguageType CurrentLanguage =>
            _userSettingSo != null ? _userSettingSo.userData.language : LanguageType.ko;

        public static void SetItemDescSheet(CSVItemSO itemDescSheet)
        {
            _itemDescSheet = itemDescSheet;
        }

        public static void SetUserSettingSO(UserSettingSO userSettingSo)
        {
            _userSettingSo = userSettingSo;
        }

        public static string Get(string key, string fallbackValue)
        {
            if (string.IsNullOrWhiteSpace(key) || _itemDescSheet == null)
                return NormalizeFallbackValue(fallbackValue);

            var localizedValue = GetSheetValue(_itemDescSheet, key, CurrentLanguage);
            return string.IsNullOrEmpty(localizedValue)
                ? NormalizeFallbackValue(fallbackValue)
                : NormalizeSheetValue(localizedValue);
        }

        public static string GetSheetValue(CSVItemSO sheet, string key, LanguageType language)
        {
            if (language is not (LanguageType.cn or LanguageType.ja))
                return sheet.GetValue(key, language.ToString());

            var column = language == LanguageType.cn ? "CN" : "JA";
            var value = sheet.headers?.Contains(column) == true ? sheet.GetValue(key, column) : null;
            return string.IsNullOrEmpty(value) ? sheet.GetValue(key, "KO") : value;
        }

        public static string ReplaceSheetTextSeparators(string value)
        {
            if (string.IsNullOrEmpty(value))
                return value;

            var result = new System.Text.StringBuilder(value.Length);
            for (var i = 0; i < value.Length; i++)
            {
                var current = value[i];
                result.Append(current == '/' && (i == 0 || value[i - 1] != '<') ? ',' : current);
            }

            return result.ToString();
        }

        private static string NormalizeSheetValue(string value)
        {
            return ReplaceSheetTextSeparators(value)
                .Replace("\\n", "\n")
                .Replace("\\", "/");
        }

        private static string NormalizeFallbackValue(string value)
        {
            return (value ?? string.Empty)
                .Replace("\\n", "\n")
                .Replace("\\", "/");
        }

    }
}
