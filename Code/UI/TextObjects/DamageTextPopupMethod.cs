using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Code.UI.TextObjects
{
    [Serializable]
    public class DamageTextPopupMethod : ITextPopupMethod
    {
        public void ShowPopup(TextObject obj, TextMeshPro text, float duration)
        {
            float scaleTime = 0.1f;
            float fadeTime = 0.5f;
            Vector3 originalScale = obj.transform.localScale;

            text.DOKill();
            obj.DOKill();
            
            Sequence seq = DOTween.Sequence();
            seq.AppendCallback(() => obj.transform.localScale *= 1.5f);
            seq.Join(text.DOFade(1, 0));
            seq.Append(obj.transform.DOScale(originalScale, scaleTime));
            seq.Join(obj.transform.DOShakePosition(0.2f, 0.1f, 30));
            seq.AppendInterval(duration);
            seq.Join(text.DOFade(0, fadeTime));
            seq.AppendCallback(obj.Disable);
        }
    }
}