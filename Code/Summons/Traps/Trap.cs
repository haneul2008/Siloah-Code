using Code.Combat.Attacks;
using Code.Extensions;
using Code.Summons.Base;
using Code.Contexts.Summons;
using UnityEngine;
using UnityEngine.Events;

namespace Assets.Code.Summons.Traps
{
    public abstract class Trap : PoolingSummon<SummonContext>, IAttackSource
    {
        public IAttackSource Source { get; private set; }
        public bool IsTrapActive { get; set; } = true;
        public UnityEvent<Trap> OnTrapped;

        [SerializeField] protected LayerMask targetLayer;

        public override void SetUp(SummonContext context)
        {
            base.SetUp(context);
            
            if(context.Owner is IAttackSource source) Source = source;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (IsTrapActive == false || other.gameObject.IsSameLayer(targetLayer) == false) return;

            OnTrapped?.Invoke(this);
            Trapped();
            Release();
            IsTrapActive = false;
        }

        protected abstract void Trapped();
    }
}