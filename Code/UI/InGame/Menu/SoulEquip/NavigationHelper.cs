using System;
using Code.UI.InGame.CustomElements.Navigation;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Code.UI.InGame.Menu.SoulEquip
{
    public class NavigationHelper : MonoBehaviour
    {
        [SerializeField] private SoulCellList soulList;
        [SerializeField] private CustomRadialSlotList list;
        [SerializeField] private UIViewElement element;

        private void Awake()
        {
            list.OnRealign += HandleRealign;
            if (soulList.IsActive)
                element.AddState(UIStringKeys.ShowKey, 10).Forget();
        }

        private void OnDestroy()
        {
            list.OnRealign -= HandleRealign;
        }

        private void HandleRealign()
        {
            if (!soulList.IsActive)
            {
                element.RemoveState(UIStringKeys.ShowKey).Forget();
                return;
            }

            element.AddState(UIStringKeys.ShowKey, 10).Forget();

            if (list.CanNavigate(NavigateDirection.Up))
                element.AddState(UIStringKeys.UpKey, 0).Forget();
            else
                element.RemoveState(UIStringKeys.UpKey).Forget();

            if (list.CanNavigate(NavigateDirection.Down))
                element.AddState(UIStringKeys.DownKey, 0).Forget();
            else
                element.RemoveState(UIStringKeys.DownKey).Forget();
        }
    }
}