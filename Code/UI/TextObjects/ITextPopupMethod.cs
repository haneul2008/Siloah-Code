using TMPro;

namespace Code.UI.TextObjects
{
    public interface ITextPopupMethod
    {
        public abstract void ShowPopup(TextObject obj, TextMeshPro text, float duration);
    }
}