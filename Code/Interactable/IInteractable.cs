using UnityEngine;

namespace Code.Interactable
{
    public interface IInteractable
    {
        Transform Transform { get; }
        float InteractionUIOffsetYPos { get; }
        
        //상호작용 대상으로 선택 되었을 때
        void Select(bool isSelect);
        
        //상호작용
        void Interact(Transform owner);
    }
}