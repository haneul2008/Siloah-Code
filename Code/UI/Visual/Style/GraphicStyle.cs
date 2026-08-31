using System;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.Visual.Style
{
    public class GraphicStyle : BaseStyle<Graphic, GraphicStyleData>
    {
        private Tweener _colorTweener;

        protected override async UniTask ApplyStyle(GraphicStyleData currentState)
        {
            var graphic = target;
            if (graphic == null) return;
            var applyToken = ApplyCancellationToken;
            var disableToken = DisableCancellationToken;

            _colorTweener?.Kill();
            if (_isInitialized && currentState.Duration > 0f)
            {
                try
                {
                    _colorTweener = graphic.DOColor(currentState.Color, currentState.Duration)
                        .SetEase(currentState.Ease)
                        .SetUpdate(true)
                        .SetLink(graphic.gameObject, LinkBehaviour.KillOnDisable);
                    await _colorTweener.AsyncWaitForCompletion().AsUniTask().AttachExternalCancellation(applyToken);
                }
                catch (OperationCanceledException)
                {
                    _colorTweener?.Kill();
                    if (!applyToken.IsCancellationRequested && graphic != null)
                    {
                        graphic.color = currentState.Color;
                    }

                    return;
                }
            }

            if (graphic != null)
            {
                graphic.color = currentState.Color;
            }
        }
    }
    [Serializable]
    public class GraphicStyleData : BaseStyleData
    {
        public Color Color = Color.white;
    }
}
