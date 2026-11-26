using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace Code.UI.Visual.Effect
{
    public class ShakePositionEffect : BaseEffect<RectTransform, ShakeData>
    {
        private Tweener _positionTweener;
        private Vector2? _origin;

        protected override void Start()
        {
            base.Start();
            _origin = target.anchoredPosition;
        }

        protected override async UniTask ApplyEffect(ShakeData effect)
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
                    _positionTweener = rectTransform.DOShakeAnchorPos(effect.Duration, effect.Strength)
                        .SetEase(effect.Ease)
                        .SetUpdate(true)
                        .SetLink(rectTransform.gameObject, LinkBehaviour.KillOnDisable);

                    await UniTask.WaitForSeconds(effect.Duration, true, cancellationToken: waitTokenSource.Token);
                    // Debug.Log("I still can recall~");
                }
                catch (OperationCanceledException)
                {
                    KillTweens();
                    // if (!applyToken.IsCancellationRequested && rectTransform != null)
                    // {
                    //     ApplyCompletedState(rectTransform, effect);
                    // }

                    return;
                }
                finally
                {
                    // Debug.Log("finally!!!!!!!!!!! ");
                    waitTokenSource.Dispose();
                    if (_origin.HasValue)
                        rectTransform.anchoredPosition = _origin.Value;
                }

                if (rectTransform != null)
                {
                    // ApplyCompletedState(rectTransform, effect);
                }
            }
            else
            {
                waitTokenSource.Dispose();
                // ApplyCompletedState(rectTransform, effect);
            }
        }

        private void KillTweens()
        {
            _positionTweener?.Kill();
            _positionTweener = null;
        }

        private void ApplyCompletedState(Transform tr, ShakeData currentState)
        {
            _positionTweener?.Complete();
        }
    }
}