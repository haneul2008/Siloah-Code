using Code.Entities.StatSystem;
using Code.Modules;
using UnityEngine;

namespace Code.Statuses.Impl
{
    public class EntitySlowStatus : Status
    {
        [SerializeField] private StatSO moveSpeedMultiplierStat;
        
        private EntityStatCompo _statCompo;
        
        public override void Initialize(ModuleOwner owner)
        {
            base.Initialize(owner);
            
            _statCompo = owner.GetModule<EntityStatCompo>();
            Debug.Assert(_statCompo != null, $"Stat component is null : {gameObject.name}");
        }

        public override void Apply(StatusPayLoad payLoad)
        {
            base.Apply(payLoad);
            
            _statCompo.AddPercentModifier(moveSpeedMultiplierStat, this, payLoad.value);
        }

        public override void Refresh(StatusPayLoad payLoad)
        {
            _statCompo.RemoveModifier(moveSpeedMultiplierStat, this);
            
            base.Refresh(payLoad);
        }

        public override void End()
        {
            _statCompo.RemoveModifier(moveSpeedMultiplierStat, this);
        }
    }
}