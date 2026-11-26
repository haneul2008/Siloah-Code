using Code.Entities.Modules;
using Code.Modules;
using UnityEngine;

namespace Code.Statuses.Impl
{
    public class GravityShiftStatus : Status
    {
        protected EntityMovement _ownerMovement;

        public override void Initialize(ModuleOwner owner)
        {
            base.Initialize(owner);
            
            _ownerMovement = owner.GetModule<EntityMovement>();
        }

        public override void Apply(StatusPayLoad payLoad)
        {
            base.Apply(payLoad);
            
            if(Mathf.Approximately(payLoad.value, 0f))
            {
                _ownerMovement.RemoveGravityMuliplier(this);
                _ownerMovement.StopMovement();
                _ownerMovement.SetUseGravity(false);
            }
            else
            {
                _ownerMovement.SetGravityMultiplier(this, payLoad.value, true);
            }
        }

        public override void End()
        {
            base.End();

            _ownerMovement.SetUseGravity(true);
            _ownerMovement.RemoveGravityMuliplier(this);
        }
    }
}
