using DependencyInjection.Runtime;
using Code.UI.TextObjects;
using EventSystem;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;
using Work.Common.Core.GondrLib.ObjectPool.RunTime;
using Random = UnityEngine.Random;

namespace Code.UI
{
    public class DamageTextSpawner : MonoBehaviour
    {
        [Inject] private PoolManagerMono _poolManager;

        [SerializeField] private GameEventChannelSO feedbackChannel;
        [SerializeField] private PoolItemSO textItemData;
        [SerializeField] private TextInfoSO textInfoData;
        [SerializeField] private float duration;

        [SerializeField] private Vector3 spawnOffset;
        [SerializeField] private Vector3 randomPosOffset;

        [SerializeField] private int damageStepValue; //강력해 보이는 피드백으로 강화되는 데미지 값
        [SerializeField] private Gradient colorGradient;

        [Header("Size Limit")]
        [SerializeField, Min(0.01f)] private float maxTextObjectScale = 1.8f;
        [SerializeField, Min(0.01f)] private float popupStartScaleMultiplier = 1.5f;
        [SerializeField, Min(0.01f)] private float maxFontSize = 4f;

        [Header("Critical")]
        [SerializeField] private Color criticalColor = new(1f, 0.72f, 0.15f);
        [SerializeField] private float criticalScaleMultiplier = 1.35f;
        [SerializeField] private float criticalFontSizeMultiplier = 1.15f;
        [SerializeField] private float criticalDurationMultiplier = 1.2f;
        [SerializeField] private Vector3 criticalSpawnOffset = new(0f, 0.2f, 0f);
        [SerializeField] private string criticalTextFormat = "CRIT {0}";

        [Header("Power")]
        [SerializeField] private Color powerColor = new(1f, 0.45f, 0.12f);
        [SerializeField] private float powerScaleMultiplier = 1.1f;
        [SerializeField] private float powerFontSizeMultiplier = 1.05f;
        [SerializeField] private float powerDurationMultiplier = 1.05f;

        [Header("Kill")]
        [SerializeField] private float killScaleMultiplier = 1.08f;
        [SerializeField] private float killDurationMultiplier = 0.9f;
        
        private void Awake()
        {
            feedbackChannel.AddListener<DamageTextFeedbackEvent>(HandleDamageTextFeedback);
        }

        private void OnDestroy()
        {
            feedbackChannel.RemoveListener<DamageTextFeedbackEvent>(HandleDamageTextFeedback);
        }

        private void HandleDamageTextFeedback(DamageTextFeedbackEvent evt)
        {
            ShowPopupText(evt.damage, evt.position, evt.isCritical, evt.isPower, evt.isKill, evt.forceColor);
        }

        public void ShowPopupText(int damage, Vector3 position, bool isCritical)
        {
            ShowPopupText(damage, position, isCritical, false, false);
        }

        public void ShowPopupText(int damage, Vector3 position, bool isCritical, bool isPower, bool isKill, Color forceColor = default)
        {
            TextObject textObject = _poolManager.Pop<TextObject>(textItemData);

            float safeDamageStep = Mathf.Max(damageStepValue, 1);
            float step = Mathf.Max(damage / safeDamageStep - 1f, 0f);
            float scale = 1f + step * 0.1f;
            if (isCritical)
                scale *= criticalScaleMultiplier;
            else if (isPower)
                scale *= powerScaleMultiplier;
            if (isKill)
                scale *= killScaleMultiplier;
            scale = Mathf.Min(scale, GetMaxBaseScale());
            textObject.transform.localScale = Vector3.one * scale;
            
            int colorCount = colorGradient.colorKeys.Length;
            float idx = Mathf.Min((int)step, colorCount - 1);

            Color color = colorCount > 0 ? colorGradient.Evaluate(idx / colorCount) : Color.white;
            if (isCritical)
                color = criticalColor;
            else if (isPower)
                color = powerColor;

            if (forceColor != default)
                color = forceColor;

            float rxPos = Random.Range(-randomPosOffset.x, randomPosOffset.x);
            float ryPos = Random.Range(-randomPosOffset.y, randomPosOffset.y);
            float rzPos = Random.Range(-randomPosOffset.z, randomPosOffset.z);
            Vector3 spawnPos = (position + spawnOffset) + new Vector3(rxPos, ryPos, rzPos);
            if (isCritical)
                spawnPos += criticalSpawnOffset;

            string text = isCritical ? GetCriticalText(damage) : damage.ToString();
            float fontSize = isCritical
                ? textInfoData.fontSize * criticalFontSizeMultiplier
                : isPower
                    ? textInfoData.fontSize * powerFontSizeMultiplier
                    : textInfoData.fontSize;
            fontSize = Mathf.Min(fontSize, maxFontSize);
            float textDuration = isCritical
                ? duration * criticalDurationMultiplier
                : isPower
                    ? duration * powerDurationMultiplier
                    : duration;
            if (isKill)
                textDuration *= killDurationMultiplier;
            
            textObject.ShowPopupText(
                text,
                color,
                fontSize,
                spawnPos,
                textDuration
            );
        }

        private float GetMaxBaseScale()
        {
            float safePopupMultiplier = Mathf.Max(popupStartScaleMultiplier, 0.01f);
            return maxTextObjectScale / safePopupMultiplier;
        }

        private string GetCriticalText(int damage)
        {
            if (string.IsNullOrWhiteSpace(criticalTextFormat))
                return damage.ToString();

            try
            {
                return string.Format(criticalTextFormat, damage);
            }
            catch (System.FormatException)
            {
                return damage.ToString();
            }
        }
    }
}
