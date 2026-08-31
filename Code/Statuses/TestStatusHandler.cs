using Code.Modules;
using UnityEngine;

namespace Code.Statuses
{
    public class TestStatusHandler : ModuleOwner, IStatusHandler
    {
        [SerializeField] private StatusPayLoad testPayLoad;
        
        private StatusModule _statusModule;

        protected override void Awake()
        {
            base.Awake();

            _statusModule = GetModule<StatusModule>();
        }
        public void ApplyStatus(StatusPayLoad payLoad)
        {
            _statusModule.ApplyStatus(payLoad);
            _statusModule.OnStatusEnd += HandleStatusEnd;
            
            print("----Current statuses----");
            
            foreach (StatusType statusData in _statusModule.CurrentStatuses)
                print(statusData);
            
            print("------------------------");
        }

        public void RemoveStatus(StatusType type)
        {
            _statusModule.RemoveStatus(type);
        }

        private void HandleStatusEnd(StatusType status)
        {
            _statusModule.OnStatusEnd -= HandleStatusEnd;
            print($"{status} End");
        }

        [ContextMenu("Test Apply")]
        public void TestApply()
        {
            ApplyStatus(testPayLoad);
        }
    }
}