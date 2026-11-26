using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using EasyTextEffects;
using UnityEngine;

namespace Code.UI.Visual
{
    [RequireComponent(typeof(TextEffect))]
    public class TextEffectHelper : MonoBehaviour
    {
        // Safety net for a broken/missing effect reference. Normal flow continues
        // after the effect completes, then StageIntroUI applies its hold duration.
        private const float CompletionTimeoutSeconds = 30f;

        private TextEffect textEffect;

        private void Awake()
        {
            textEffect = GetComponent<TextEffect>();
        }

        public async UniTask<bool> RefreshTextEffect(float timeoutSeconds = CompletionTimeoutSeconds)
        {
            if (textEffect == null)
            {
                Debug.LogWarning($"TextEffect is missing on {name}. Skipping text effect wait.", this);
                return true;
            }

            textEffect.Refresh();

            var statuses = textEffect.QueryEffectStatuses(
                TextEffectType.Global,
                TextEffectEntry.TriggerWhen.OnStart);

            if (statuses.Count == 0)
                return true;

            using var timeoutCancellationSource = new CancellationTokenSource();
            try
            {
                await UniTask.WaitUntil(() =>
                        textEffect == null ||
                        textEffect.QueryEffectStatuses(TextEffectType.Global, TextEffectEntry.TriggerWhen.OnStart)
                            .TrueForAll(x => x.IsComplete),
                        cancellationToken: timeoutCancellationSource.Token,
                        cancelImmediately: true)
                    .Timeout(
                        TimeSpan.FromSeconds(timeoutSeconds),
                        DelayType.UnscaledDeltaTime,
                        taskCancellationTokenSource: timeoutCancellationSource);

                return true;
            }
            catch (TimeoutException)
            {
                Debug.LogWarning(
                    $"TextEffect completion timed out on {name} after {timeoutSeconds:0.##} seconds.",
                    this);
                return false;
            }
        }
    }
}
