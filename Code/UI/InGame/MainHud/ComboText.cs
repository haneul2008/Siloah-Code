using DependencyInjection.Runtime;
using Code.Combat;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace Code.UI.InGame.MainHud
{
    public class ComboText : MonoBehaviour
    {
        [Inject] private ComboManager _comboManager;

        [SerializeField] private UIViewElement comboElement;
        [SerializeField] private TextMeshProUGUI comboText;
        [SerializeField] private TextMeshProUGUI effectText; 
        [SerializeField] private int maxComboCount;
        [SerializeField] private Gradient textColorGradient;

        private void Start()
        {
            if (_comboManager == null) return;
            _comboManager.OnComboCountChanged += HandleComboCountChange;
            _comboManager.OnComboCountResetEvent += HandleComboReset;
        }

        private void OnDestroy()
        {
            if (_comboManager == null) return;
            _comboManager.OnComboCountChanged -= HandleComboCountChange;
            _comboManager.OnComboCountResetEvent -= HandleComboReset;
        }

        private async void HandleComboCountChange(int obj)
        {
            if (obj == 0)
                return;

            comboText.text = obj.ToString();
            if (maxComboCount > 0)
                comboText.color = textColorGradient.Evaluate(Mathf.Clamp01((float)obj / maxComboCount));
            effectText.text = comboText.text;
            
            comboElement.AddState(UIStringKeys.ShowKey).Forget();
            
            await comboElement.AddState(UIStringKeys.EffectSizeKey,10);
            comboElement.AddState(UIStringKeys.ShowSizeKey).Forget();
            await comboElement.RemoveState(UIStringKeys.EffectSizeKey);
        }

        private void HandleComboReset(ComboResetType resetType)
        {
            comboElement?.RemoveState(UIStringKeys.ShowKey).Forget();
            
            comboElement?.RemoveState(UIStringKeys.ShowSizeKey);
            comboElement?.RemoveState(UIStringKeys.EffectSizeKey);
            
            if(resetType == ComboResetType.Consume)
                comboElement?.PlayEffect(UIStringKeys.EffectKey, true).Forget();
        }
    }
}
