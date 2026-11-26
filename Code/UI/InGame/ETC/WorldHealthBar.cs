using System;
using Code.Entities.Modules;
using Code.Modules;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.InGame.ETC
{
    public class WorldHealthBar : MonoBehaviour
    {
        [SerializeField] private Slider slider;
        [SerializeField] private UIViewElement element;

        // private int _maxCombo = 5;

        private bool _isShowing;

        private ModuleOwner _owner;
        // private EntityRenderer _entityRenderer;
        private Transform _followTarget;
        private Vector2 _offset = Vector2.zero;

        public Action<ModuleOwner, WorldHealthBar> OnPush;

        private void LateUpdate()
        {
            if (!_isShowing) return;
            if (_owner == null || !_owner.gameObject.activeInHierarchy)
            {
                Hide();
            }
            if (_followTarget != null)
                transform.position = _followTarget.position + (Vector3)_offset;
            // if (_entityRenderer != null)
            // {
            //     if (!_entityRenderer.IsFacingRight != _isFlipped)
            //     {
            //         _isFlipped = !_entityRenderer.IsFacingRight;
            //         if (_isFlipped) element.RemoveState(UIStringKeys.FlipKey).Forget();
            //         else element.AddState(UIStringKeys.FlipKey).Forget();
            //     }
            // }
        }

        public void Hide()
        {
            PushItem();
        }

        private async void PushItem()
        {
            _isShowing = false;
            await element.RemoveState(UIStringKeys.ShowKey, true);

            OnPush?.Invoke(_owner, this);
            // _isFlipped = false;
        }

        public void Setup(Transform followTarget, ModuleOwner targetOwner, Vector2 offset, int maxHealth,
            int currentHealth)
        {
            _isShowing = true;
            element.AddState(UIStringKeys.ShowKey).Forget();
            _owner = targetOwner;

            // _entityRenderer = targetOwner.GetModule<EntityRenderer>();
            _followTarget = followTarget;
            _offset = offset;

            // _isFlipped = _entityRenderer.IsFacingRight;

            if (maxHealth == 0)
            {
                Debug.LogWarning($"[WorldHealthBar] Max health is 0. Make it to previous value. ");
            }
            else
                slider.maxValue = maxHealth;

            SetHealthValue(currentHealth);
        }

        public void SetCurrentHealth(int currentCombo, Vector2 offset)
        {
            if (!_isShowing)
                element.AddState(UIStringKeys.ShowKey).Forget();
            SetHealthValue(currentCombo);
            _offset = offset;
        }

        private void SetHealthValue(int value)
        {
            // float ratio = (float)value / _maxCombo;
            // filler.fillAmount = ratio;
            slider.value = value;

            element.PlayEffect(UIStringKeys.EffectKey).Forget();
        }
    }
}