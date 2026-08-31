using System;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.InGame.Menu.PartEquip
{
    public class PartSlot : MonoBehaviour
    {
        [SerializeField] private PointerHandler pointerHandler;
        [SerializeField] private UIViewElement element;
        [SerializeField] private Image icon;

        public PointerHandler PointerHandler => pointerHandler;
        private int _index;
        public Action<int> OnClick;

        private void Awake()
        {
            pointerHandler.Pressed += HandlePressed;
        }

        private void OnDestroy()
        {
            pointerHandler.Pressed -= HandlePressed;
        }

        private void HandlePressed() => OnClick?.Invoke(_index);

        public void SetItem(Sprite sprite, int index)
        {
            SetLocked(false);
            _index = index;
            if (sprite == null)
            {
                element.AddState(UIStringKeys.EmptyKey, 10).Forget();
                return;
            }

            element.RemoveState(UIStringKeys.EmptyKey).Forget();
            icon.sprite = sprite;
        }

        public void SetLocked(bool isLocked)
        {
            if (isLocked)
            {
                pointerHandler.interactable = false;
            }
            else
            {
                pointerHandler.interactable = true;
            }
        }
    }
}