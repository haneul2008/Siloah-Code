using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.Visual.Style
{
    public class LayoutElementStyle : BaseStyle<LayoutElement, LayoutElementStyleData>
    {
        [SerializeField] private bool doesUsePreferredWidth;
        [SerializeField] private bool doesUsePreferredHeight;
        [SerializeField] private bool doesUseFlexibleWidth;
        [SerializeField] private bool doesUseFlexibleHeight;

        private Tweener _preferredWidthTweener;
        private Tweener _preferredHeightTweener;
        private Tweener _flexibleWidthTweener;
        private Tweener _flexibleHeightTweener;

        protected override async UniTask ApplyStyle(LayoutElementStyleData currentState)
        {
            var layout = target;
            if (layout == null) return;

            var applyToken = ApplyCancellationToken;
            var disableToken = DisableCancellationToken;

            KillTweens();

            if (_isInitialized)
            {
                var task = UniTask.CompletedTask;

                try
                {
                    if (doesUsePreferredWidth)
                    {
                        _preferredWidthTweener = DOVirtual.Float(layout.preferredWidth, currentState.PreferredWidth,
                                currentState.Duration,
                                v =>
                                {
                                    if (layout != null)
                                    {
                                        layout.preferredWidth = v;
                                    }
                                })
                            .SetEase(currentState.Ease)
                            .SetUpdate(true)
                            .SetLink(layout.gameObject, LinkBehaviour.KillOnDisable);
                        task = UniTask.WhenAll(task, _preferredWidthTweener.AsyncWaitForCompletion().AsUniTask().AttachExternalCancellation(applyToken));
                    }

                    if (doesUsePreferredHeight)
                    {
                        _preferredHeightTweener = DOVirtual.Float(layout.preferredHeight, currentState.PreferredHeight,
                                currentState.Duration,
                                v =>
                                {
                                    if (layout != null)
                                    {
                                        layout.preferredHeight = v;
                                    }
                                })
                            .SetEase(currentState.Ease)
                            .SetUpdate(true)
                            .SetLink(layout.gameObject, LinkBehaviour.KillOnDisable);
                        task = UniTask.WhenAll(task, _preferredHeightTweener.AsyncWaitForCompletion().AsUniTask().AttachExternalCancellation(applyToken));
                    }

                    if (doesUseFlexibleWidth)
                    {
                        _flexibleWidthTweener = DOVirtual.Float(layout.flexibleWidth, currentState.FlexibleWidth,
                                currentState.Duration,
                                v =>
                                {
                                    if (layout != null)
                                    {
                                        layout.flexibleWidth = v;
                                    }
                                })
                            .SetEase(currentState.Ease)
                            .SetUpdate(true)
                            .SetLink(layout.gameObject, LinkBehaviour.KillOnDisable);
                        task = UniTask.WhenAll(task, _flexibleWidthTweener.AsyncWaitForCompletion().AsUniTask().AttachExternalCancellation(applyToken));
                    }

                    if (doesUseFlexibleHeight)
                    {
                        _flexibleHeightTweener = DOVirtual.Float(layout.flexibleHeight, currentState.FlexibleHeight,
                                currentState.Duration,
                                v =>
                                {
                                    if (layout != null)
                                    {
                                        layout.flexibleHeight = v;
                                    }
                                })
                            .SetEase(currentState.Ease)
                            .SetUpdate(true)
                            .SetLink(layout.gameObject, LinkBehaviour.KillOnDisable);
                        task = UniTask.WhenAll(task, _flexibleHeightTweener.AsyncWaitForCompletion().AsUniTask().AttachExternalCancellation(applyToken));
                    }

                    await task;
                }
                catch (OperationCanceledException)
                {
                    KillTweens();
                    if (!applyToken.IsCancellationRequested && layout != null)
                    {
                        ApplyCompletedState(layout, currentState);
                    }

                    return;
                }

                if (layout != null)
                {
                    ApplyCompletedState(layout, currentState);
                }
            }
            else
            {
                ApplyCompletedState(layout, currentState);
            }
        }

        private void KillTweens()
        {
            _preferredWidthTweener?.Kill();
            _preferredHeightTweener?.Kill();
            _flexibleWidthTweener?.Kill();
            _flexibleHeightTweener?.Kill();
            _preferredWidthTweener = null;
            _preferredHeightTweener = null;
            _flexibleWidthTweener = null;
            _flexibleHeightTweener = null;
        }

        private void ApplyCompletedState(LayoutElement layout, LayoutElementStyleData currentState)
        {
            if (doesUsePreferredWidth)
            {
                layout.preferredWidth = currentState.PreferredWidth;
            }

            if (doesUsePreferredHeight)
            {
                layout.preferredHeight = currentState.PreferredHeight;
            }

            if (doesUseFlexibleWidth)
            {
                layout.flexibleWidth = currentState.FlexibleWidth;
            }

            if (doesUseFlexibleHeight)
            {
                layout.flexibleHeight = currentState.FlexibleHeight;
            }
        }
    }

    [System.Serializable]
    public class LayoutElementStyleData : BaseStyleData
    {
        public float PreferredWidth;
        public float PreferredHeight;
        public float FlexibleWidth;
        public float FlexibleHeight;
    }
}
