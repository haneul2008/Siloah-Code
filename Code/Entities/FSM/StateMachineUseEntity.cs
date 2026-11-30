using DependencyInjection.Runtime;
using System;
using UnityEngine;

namespace Code.Entities.FSM
{
    public abstract class StateMachineUseEntity : Entity
    {
        [Inject] private Injector _injector;

        [SerializeField] private StateDataListSO stateListData;
        protected EntityStateMachine _stateMachine;

        protected override void OnDestroy()
        {
            base.OnDestroy();
            _stateMachine.CurrentState?.Exit();
        }
        
        protected override void AddModules()
        {
            base.AddModules();
            
            _stateMachine = new EntityStateMachine(this, stateListData.stateDataList, _injector);
            _moduleDict.Add(_stateMachine.GetType(), _stateMachine);
        }
        
        protected abstract void Start();
        
        private void Update() => _stateMachine?.UpdateStateMachine();

        private void FixedUpdate() => _stateMachine?.FixedUpdateStateMachine();

        public void ChangeState(string newStateName, bool isForce = false)
            => _stateMachine?.ChangeState(newStateName, isForce);

        public bool IsCurrentState(string newStateName)
            => _stateMachine?.IsCurrentState(newStateName) ?? false;
    }
}
