using System;
using Code.Setting;
using Code.UI.InGame.CustomElements;
using Code.UI.InGame.Models;
using Code.UI.Interface;

namespace Code.UI.InGame.Setting.Elements
{

    public class LanguageDropdown : CustomDropdown<LanguageType>, ISettingElement, IUIBindable
    {
        public Action<bool> OnSubElementFocus { get; set; }

        public Enum BindKey => SettingUIProperty.Language;

        public void Bind(object v)
        {
            if (v is not LanguageType language) return;
            SetSelectedWithoutNotify(language);
        }

        public void Initialize()
        {
        }

        public override void HandleExpand(bool expanded)
        {
            base.HandleExpand(expanded);
            OnSubElementFocus?.Invoke(expanded);
        }
    }
}
