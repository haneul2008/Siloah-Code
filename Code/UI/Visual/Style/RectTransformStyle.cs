using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace Code.UI.Visual.Style
{
    public class RectTransformStyle : BaseStyle<RectTransform, RectTransformStyleData>
    {
        [SerializeField] private bool doesUseSize;
        [SerializeField] private bool doesUsePosition;

        private Tweener _sizeTweener;
        private Tweener _positionTweener;

        protected override async UniTask ApplyStyle(RectTransformStyleData currentState)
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
                    if (doesUseSize)
                    {
                        _sizeTweener = rectTransform.DOSizeDelta(currentState.SizeDelta, currentState.Duration)
                            .SetEase(currentState.Ease)
                            .SetUpdate(true)
                            .SetLink(rectTransform.gameObject, LinkBehaviour.KillOnDisable);
                    }

                    if (doesUsePosition)
                    {
                        _positionTweener = rectTransform.DOAnchorPos(currentState.Position, currentState.Duration)
                            .SetEase(currentState.Ease)
                            .SetUpdate(true)
                            .SetLink(rectTransform.gameObject, LinkBehaviour.KillOnDisable);
                    }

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
            _sizeTweener?.Kill();
            _positionTweener?.Kill();
            _sizeTweener = null;
            _positionTweener = null;
        }

        private void ApplyCompletedState(RectTransform rectTransform, RectTransformStyleData currentState)
        {
            if (doesUseSize)
            {
                rectTransform.sizeDelta = currentState.SizeDelta;
            }

            if (doesUsePosition)
            {
                rectTransform.anchoredPosition = currentState.Position;
            }
        }
    }

    [Serializable]
    public class RectTransformStyleData : BaseStyleData
    {
        public Vector2 SizeDelta;
        public Vector2 Position;
    }
}
