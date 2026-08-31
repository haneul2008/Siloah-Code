using Code.UI.InputBind;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Code.UI.InGame
{
    public class PlayerKeyIcon : KeyIcon
    {
        [SerializeField] private string key;
        [SerializeField] private int idx = -1;
        [SerializeField] private UIInputBindSO keyBind;
        [SerializeField] private bool isPlayer = true;

        private string _realKey;

        private void OnEnable()
        {
            SetKeyIcon();
        }

        protected override void Awake()
        {
            base.Awake();
            keyBind.OnKeyChanged += HandleKeyChange;
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            keyBind.OnKeyChanged -= HandleKeyChange;
        }

        private void HandleKeyChange()
        {
            SetKeyIcon();
        }

        public void SetKey(string k)
        {
            key = k;
            SetKeyIcon();
        }

        private void SetKeyIcon()
        {
            if (isPlayer)
                _realKey = keyBind.GetPlayerKey(key, idx);
            else
                _realKey = keyBind.GetUIKey(key, idx);
            SetIcon(_realKey);
        }
    }
}
