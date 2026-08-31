using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Code.UI.InGame.MainHud
{
    public class ControlReference : MonoBehaviour
    {
        [SerializeField] private UIViewElement element;

        public void SetActive(bool active)
        {
            if (active)
                element.RemoveState(UIStringKeys.InactiveKey).Forget();
            else
                element.AddState(UIStringKeys.InactiveKey).Forget();
        }
    }
}