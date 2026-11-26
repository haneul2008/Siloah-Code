using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace Code.UI.Visual.Effect
{
    public class ShakeScaleEffect : BaseEffect<Transform, ShakeData>
    {
        private Tweener _scaleTweener;

        protected override async UniTask ApplyEffect(ShakeData effect)
        {
            var tr = target;
            if (tr == null) return;

            var applyToken = ApplyCancellationToken;
            var disableToken = DisableCancellationToken;
            var waitTokenSource = CancellationTokenSource.CreateLinkedTokenSource(applyToken, disableToken);

            KillTweens();

            if (_isInitialized)
            {
                try
                {
                    _scaleTweener = tr.DOShakeScale(effect.Duration, effect.Strength)
                        .SetEase(effect.Ease)
                        .SetUpdate(true)
                        .SetLink(tr.gameObject, LinkBehaviour.KillOnDisable);

                    await UniTask.WaitForSeconds(effect.Duration, true, cancellationToken: waitTokenSource.Token);
                }
                catch (OperationCanceledException)
                {
                    ApplyCompletedState(tr, effect);
                    return;
                }
                finally
                {
                    waitTokenSource.Dispose();
                }
            }
            else
            {
                waitTokenSource.Dispose();
            }
        }

        private void KillTweens()
        {
            _scaleTweener?.Kill();
            _scaleTweener = null;
        }

        private void ApplyCompletedState(Transform tr, ShakeData currentState)
        {
            _scaleTweener?.Complete();
        }
    }
}