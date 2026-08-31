using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using EventSystem;
using UnityEngine;

namespace Code.UI.UIStateMachine
{
    public abstract class SubUIStateMachine : UIStateMachine<ISubUIState, SubUIChangeEvent>, IMainUIState
    {
        public GameObject GameObject => gameObject;
        public abstract UIStateType StateType { get; }
        public abstract bool DoesStop { get; }
        public abstract bool OffPlayerInput { get; }

        public virtual UniTask OnEnter()
        {
            return InitializeStates();
        }

        public virtual async UniTask OnExit()
        {
            List<UniTask> tasks = new List<UniTask>();
            foreach (var state in StateDictionary.Values)
            {
                tasks.Add(state.OnExit());
            }

            await UniTask.WhenAll(tasks);
        }
    }
}
