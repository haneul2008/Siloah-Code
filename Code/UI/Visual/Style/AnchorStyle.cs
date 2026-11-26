using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace Code.UI.Visual.Style
{
    public class AnchorStyle : BaseStyle<RectTransform, AnchorStyleData>
    {
        private Tweener _minAnchorTweener;
        private Tweener _maxAnchorTweener;

        protected override async UniTask ApplyStyle(AnchorStyleData currentState)
        {
            var rectTransform = target;
            if (rectTransform == null) return;

            var applyToken = ApplyCancellationToken;
            var disableToken = DisableCancellationToken;
            var waitTokenSource = CancellationTokenSource.CreateLinkedTokenSource(applyToken, disableToken);

            KillTweens();

            if (_isInitialized)
            {
                try
                {
                    _minAnchorTweener = rectTransform.DOAnchorMin(currentState.MinAnchor, currentState.Duration)
                        .SetEase(currentState.Ease)
                        .SetUpdate(true)
                        .SetLink(rectTransform.gameObject, LinkBehaviour.KillOnDisable);

                    _maxAnchorTweener = rectTransform.DOAnchorMax(currentState.MaxAnchor, currentState.Duration)
                        .SetEase(currentState.Ease)
                        .SetUpdate(true)
                        .SetLink(rectTransform.gameObject, LinkBehaviour.KillOnDisable);

                    await UniTask.WaitForSeconds(currentState.Duration, true, cancellationToken: waitTokenSource.Token);
                }
                catch (OperationCanceledException)
                {
                    KillTweens();
                    if (!applyToken.IsCancellationRequested && rectTransform != null)
                    {
                        ApplyCompletedState(rectTransform, currentState);
                    }

                    return;
                }
                finally
                {
                    waitTokenSource.Dispose();
                }

                if (rectTransform != null)
                {
                    ApplyCompletedState(rectTransform, currentState);
                }
            }
            else
            {
                waitTokenSource.Dispose();
                ApplyCompletedState(rectTransform, currentState);
            }
        }

        private void KillTweens()
        {
            _minAnchorTweener?.Kill();
            _maxAnchorTweener?.Kill();
            _minAnchorTweener = null;
            _maxAnchorTweener = null;
        }

        private void ApplyCompletedState(RectTransform rectTransform, AnchorStyleData currentState)
        {
                rectTransform.anchorMin = currentState.MinAnchor;
                rectTransform.anchorMax = currentState.MaxAnchor;
        }
    }

    [Serializable]
    public class AnchorStyleData : BaseStyleData
    {
        public Vector2 MinAnchor;
        public Vector2 MaxAnchor;
    }
}