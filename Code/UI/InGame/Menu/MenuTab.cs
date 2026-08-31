using System;
using Code.UI.Interface;
using Code.UI.UIStateMachine;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using EventSystem;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.InGame.Menu
{
    public class MenuTab : MonoBehaviour
    {
        [SerializeField] private UIViewElement element;
        [SerializeField] private UIStateType tabState;

        public UIStateType TabState => tabState;
        public void SetOpened(bool opened)
        {
            if (opened)
                element.AddState(UIStringKeys.OpenKey).Forget();
            else
                element.RemoveState(UIStringKeys.OpenKey).Forget();
        }
    }
}
