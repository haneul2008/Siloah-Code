using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Code.UI.TextObjects
{
    [Serializable]
    public class DescriptionTextPopupMethod : ITextPopupMethod
    {
        public void ShowPopup(TextObject obj, TextMeshPro text, float duration)
        {
            float fadeTime = 1.5f;
            float outTime = fadeTime / 3f;
            Vector3 originalScale = obj.transform.localScale;
            Vector3 originalPosition = obj.transform.position;

            Vector3 minScale = originalScale * 0.2f;
            
            text.DOKill();
            obj.DOKill();
            
            Sequence seq = DOTween.Sequence();
            seq.AppendCallback(() => obj.transform.localScale = minScale);
            seq.JoinCallback(() => obj.transform.position += Vector3.up * -0.6f);
            seq.Join(text.DOFade(0, 0));
            seq.Append(obj.transform.DOScale(originalScale, fadeTime));
            seq.Join(text.DOFade(1, fadeTime));
            seq.Join(obj.transform.DOMoveY(originalPosition.y, fadeTime));
            seq.AppendInterval(duration);
            seq.Append(obj.transform.DOScale(minScale, outTime));
            seq.Join(text.DOFade(0, outTime));
            seq.Join(obj.transform.DOMoveY(obj.transform.position.y + 0.3f, outTime));
            seq.AppendCallback(obj.Disable);
        }
    }
}