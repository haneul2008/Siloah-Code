using Code.Entities.Modules;
using Code.Modules;
using Code.Statuses;
using UnityEngine;

namespace Assets.Code.Statuses.Impl
{
    public class SinkStatus : Status
    {
        [SerializeField] private float fallThreshold = -0.15f;

        private StatusModule _statusModule;
        private EntityMovement _ownerMovement;
        private IStatusHandler _ownerHandler;

        public override void Initialize(ModuleOwner owner)
        {
            base.Initialize(owner);

            _ownerHandler = owner as IStatusHandler;
            _ownerMovement = owner.GetModule<EntityMovement>();
            _statusModule = owner.GetModule<StatusModule>();
            Debug.Assert(_ownerHandler != null, $"Owner is not Status handler");
        }

        public override void UpdateStatus()
        {
            base.UpdateStatus();

            if(_ownerMovement.VerticalVelocity < fallThreshold && _statusModule.Has(StatusType.INBUBBLE) == false)
            {
                StatusPayLoad bubblePayload = new StatusPayLoad(StatusType.INBUBBLE, float.MaxValue, _value);
                _ownerHandler.ApplyStatus(bubblePayload);
            }
        }
    }
}