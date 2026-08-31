using UnityEngine;
using DeviceType = Code.Setting.DeviceType;

namespace Code.UI.InGame.Title
{
    public class SpriteKeyIcon : PlayerKeyIcon
    {
        private SpriteRenderer _keySprite;

        protected override void Awake()
        {
            base.Awake();
            _keySprite = GetComponent<SpriteRenderer>();
        }

        public override void SetIcon(string key, DeviceType deviceType = DeviceType.None)
        {
            _key = key.ToLower();
            _deviceType = deviceType; 
            if (deviceType == DeviceType.None)
                _keySprite.sprite = iconData.GetIcon(key);
            else
                _keySprite.sprite = iconData.GetIcon(key, deviceType);
        }
    }
}