using Code.Core;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

namespace Code.UI.InGame
{
    public abstract class ItemDesc<T> : MonoBehaviour where T : DisplayableSO
    {
        [SerializeField] private Image icon;
        [SerializeField] private TextMeshProUGUI namePlate;
        [SerializeField] private TextMeshProUGUI description;

        private T _targetData;

        private void Awake()
        {
            LocalizationSettings.SelectedLocaleChanged += HandleSelectedLocaleChanged;
            SetInfo(null);
        }

        private void OnDestroy()
        {
            LocalizationSettings.SelectedLocaleChanged -= HandleSelectedLocaleChanged;
        }

        private void HandleSelectedLocaleChanged(Locale _)
        {
            SetInfo(_targetData);
        }

        public virtual void SetInfo(T targetData)
        {
            _targetData = targetData;

            if (targetData == null)
            {
                icon.gameObject.SetActive(false);
                namePlate.gameObject.SetActive(false);
                if (description)
                    description.gameObject.SetActive(false);
                return;
            }

            icon.gameObject.SetActive(true);
            namePlate.gameObject.SetActive(true);
            if (description)
                description.gameObject.SetActive(true);

            icon.sprite = targetData.Icon;
            namePlate.text = targetData.DisplayName;
            if (description)
                description.text = targetData.Description;
        }
    }
}
