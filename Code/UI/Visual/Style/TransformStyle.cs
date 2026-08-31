using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace Code.UI.Visual.Style
{
    public class TransformStyle : BaseStyle<Transform, TransformStyleData>
    {
        [SerializeField] private bool useScale = true;
        [SerializeField] private bool useRotation = false;

        private Tweener _scaleTweener;
        private Tweener _rotateTweener;

        protected override async UniTask ApplyStyle(TransformStyleData currentState)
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
                    var targetScaleVec3 = new Vector3(currentState.Scale.x, currentState.Scale.y, 1);

                    if (useScale)
                    {
                        _scaleTweener = tr.DOScale(targetScaleVec3, currentState.Duration)
                            .SetEase(currentState.Ease)
                            .SetUpdate(true)
                            .SetLink(tr.gameObject, LinkBehaviour.KillOnDisable);
                    }

                    if (useRotation)
                    {
                        _rotateTweener = tr.DORotate(currentState.Rotation, currentState.Duration)
                            .SetEase(currentState.Ease)
                            .SetUpdate(true)
                            .SetLink(tr.gameObject, LinkBehaviour.KillOnDisable);
                    }

                    await UniTask.WaitForSeconds(currentState.Duration, true, cancellationToken: waitTokenSource.Token);
                }
                catch (OperationCanceledException)
                {
                    if (!applyToken.IsCancellationRequested && tr != null)
                    {
                        ApplyCompletedState(tr, currentState);
                    }

                    return;
                }
                finally
                {
                    waitTokenSource.Dispose();
                }

                if (tr != null)
                {
                    ApplyCompletedState(tr, currentState);
                }
            }
            else
            {
                waitTokenSource.Dispose();
                ApplyCompletedState(tr, currentState);
            }
        }

        private void KillTweens()
        {
            _scaleTweener?.Kill();
            _rotateTweener?.Kill();
            _scaleTweener = null;
            _rotateTweener = null;
        }

        private void ApplyCompletedState(Transform tr, TransformStyleData currentState)
        {
            if (useScale)
            {
                tr.localScale = new Vector3(currentState.Scale.x, currentState.Scale.y, 1);
            }

            if (useRotation)
            {
                tr.rotation = Quaternion.Euler(currentState.Rotation);
            }
        }
    }

    [Serializable]
    public class TransformStyleData : BaseStyleData
    {
        public Vector2 Scale = Vector2.one;
        public Vector3 Rotation = Vector3.zero;
    }
}
