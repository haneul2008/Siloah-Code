using DG.Tweening;
using GondrLib.ObjectPool.RunTime;
using TMPro;
using UnityEngine;

namespace Code.UI.TextObjects
{
    public class TextObject : MonoBehaviour, IPoolable
    {
        [SerializeField] private TextMeshPro popupText;
        [SerializeReference, SubclassSelector] private ITextPopupMethod popupMethod;
        [SerializeField] private float testDuration = 2f;
        private Pool _pool;
        [field: SerializeField] public PoolItemSO PoolItem { get; private set; }
        public GameObject GameObject => this ? gameObject : null;
        
        public void SetUpPool(Pool pool) => _pool = pool;

        public void Disable()
        {
            _pool.Push(this);
        }

        public void ResetItem()
        {
            transform.localScale = Vector3.one;
            popupText.alpha = 1f;
        }

        public void SetTextInfo(Color textColor, float fontSize, Vector3 position)
        {
            popupText.color = textColor;
            popupText.fontSize = fontSize;
            transform.position = position;
        }
        
        public void ShowPopupText(string text, TextInfoSO textInfo, Vector3 position, float duration)
        {
            ShowPopupText(text, textInfo.textColor, textInfo.fontSize, position, duration);
        }
        
        public void ShowPopupText(string text, Color textColor, float fontSize, Vector3 position, float duration)
        {
            SetTextInfo(textColor, fontSize, position);
            popupText.SetText(text);
            
            popupMethod?.ShowPopup(this, popupText, duration);
        }

        [ContextMenu("Test Show Popup")]
        private void TestPopupText()
        {
            popupMethod?.ShowPopup(this, popupText, testDuration);
        }
    }
}
