using Code.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.InGame
{
    public abstract class ItemDesc<T> : MonoBehaviour where T:DisplayableSO
    {
        [SerializeField] private Image icon;
        [SerializeField] private TextMeshProUGUI namePlate;
        [SerializeField] private TextMeshProUGUI description;

        public virtual void SetInfo(T targetData)
        {
            if (targetData == null)
            {
                icon.gameObject.SetActive(false);
                namePlate.gameObject.SetActive(false);
                description.gameObject.SetActive(false);
                return;
            }
            
            icon.gameObject.SetActive(true);
            namePlate.gameObject.SetActive(true);
            description.gameObject.SetActive(true);
            
            icon.sprite = targetData.Icon;
            namePlate.text = targetData.DisplayName;
            description.text = targetData.Description;
        }
    }
}