using System;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace Code.UI.Visual.Style
{
    public class CanvasGroupStyle : BaseStyle<CanvasGroup, CanvasGroupStyleData>
    {
        private Tweener _alphaTweener;

        protected override async UniTask ApplyStyle(CanvasGroupStyleData currentState)
        {
            var canvasGroup = target;
            if (canvasGroup == null) return;
            var applyToken = ApplyCancellationToken;
            var disableToken = DisableCancellationToken;

            _alphaTweener?.Kill();
            _alphaTweener = null;
            if (_isInitialized && currentState.Duration > 0f)
            {
                try
                {
                    _alphaTweener = DOVirtual.Float(canvasGroup.alpha, currentState.Alpha, currentState.Duration, value =>
                        {
                            if (canvasGroup != null)
                            {
                                canvasGroup.alpha = value;
                            }
                        })
                        .SetEase(currentState.Ease)
                        .SetUpdate(true)
                        .SetLink(canvasGroup.gameObject, LinkBehaviour.KillOnDisable);
                    await _alphaTweener.AsyncWaitForCompletion().AsUniTask().AttachExternalCancellation(applyToken);
                }
                catch (OperationCanceledException)
                {
                    _alphaTweener?.Kill();
                    if (!applyToken.IsCancellationRequested && canvasGroup != null)
                    {
                        canvasGroup.alpha = currentState.Alpha;
                    }

                    return;
                }
            }

            if (canvasGroup != null)
            {
                canvasGroup.alpha = currentState.Alpha;
            }
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            _alphaTweener?.Kill();
            _alphaTweener = null;
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            _alphaTweener?.Kill();
            _alphaTweener = null;
        }
    }

    [Serializable]
    public class CanvasGroupStyleData : BaseStyleData
    {
        public float Alpha = 1;
    }
}
