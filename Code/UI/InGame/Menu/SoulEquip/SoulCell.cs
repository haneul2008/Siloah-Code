using Code.Souls.Core;
using Cysharp.Threading.Tasks;

namespace Code.UI.InGame.Menu.SoulEquip
{
    public class SoulCell : ItemCell<SoulDataSO>
    {
        public void SetNext(bool isNext)
        {
            if (isNext)
                element.AddState(UIStringKeys.NextKey).Forget();
            else
                element.RemoveState(UIStringKeys.NextKey).Forget();
        }
        public void SetEmpty(bool empty)
        {
            if (empty)
            {
                element.AddState(UIStringKeys.EmptyKey).Forget();
                PointerHandler.interactable = false;
            }
            else
            {
                element.RemoveState(UIStringKeys.EmptyKey).Forget();
                PointerHandler.interactable = true;
            }
        }
    }
}