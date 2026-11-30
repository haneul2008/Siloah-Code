using DependencyInjection.Runtime.Extensions;
using DependencyInjection.Runtime;
using Code.Combat;
using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Contexts.Explosions;
using Code.Effects;
using Code.Entities;
using Code.Modules;
using Code.Summons.Explosions;
using UnityEngine;

namespace Code.Statuses.Impl
{
    public class InBubbleStatus : GravityShiftStatus
    {
        [Inject] private Injector _injector;

        [SerializeField] private PlayParticleVFX bubbleEffect;
        [SerializeField] private GameObject explosionPrefab;

        private HealthModule _ownerHealth;
        private IStatusHandler _ownerHandler;
        private StatusModule _statusModule;
        private bool _isAlreadyBubbleApplied;

        public override void Initialize(ModuleOwner owner)
        {
            base.Initialize(owner);

            _ownerHandler = owner as IStatusHandler;
            Debug.Assert(_ownerHandler != null, $"Owner is not Status handler");

            _ownerHealth = owner.GetModule<HealthModule>();
            _statusModule = owner.GetModule<StatusModule>();

            _ownerMovement.OnLandedEvent.AddListener(HandleOwnerLanded);
            _ownerHealth.OnDeadEvent.AddListener(HandleOwnerDeath);
        }

        private void OnDestroy()
        {
            _ownerMovement.OnLandedEvent.RemoveListener(HandleOwnerLanded);
            _ownerHealth.OnDeadEvent.RemoveListener(HandleOwnerDeath);
        }

        private void HandleOwnerLanded() => _isAlreadyBubbleApplied = false;

        public override void Apply(StatusPayLoad payLoad)
        {
            if (_isAlreadyBubbleApplied)
            {
                _ownerHandler.RemoveStatus(StatusType.INBUBBLE);
                return;
            }

            base.Apply(payLoad);

            bubbleEffect.PlayVFX(_owner.transform.position, Quaternion.identity);

            _isAlreadyBubbleApplied = true;

            _ownerHealth.OnHitEvent.AddListener(HandleHit);
            _ownerMovement.OnLandedEvent.AddListener(HandleOwnerLand);
        }

        public override void Refresh(StatusPayLoad payLoad)
        {
            if (_isAlreadyBubbleApplied) return;

            base.Refresh(payLoad);
        }

        public override void End()
        {
            base.End();

            bubbleEffect.StopVFX();

            _ownerHealth.OnHitEvent.RemoveListener(HandleHit);
            _ownerMovement.OnLandedEvent.RemoveListener(HandleOwnerLand);

            _ownerHandler.RemoveStatus(StatusType.SINK);
        }

        public override void UpdateStatus()
        {
            base.UpdateStatus();

            if (_ownerMovement.VerticalVelocity > 0f)
                _ownerHandler.RemoveStatus(StatusType.INBUBBLE);
        }

        private void HandleHit(IDamageContext dmgContext, int damage)
        {
            if (dmgContext?.Source is Entity == false) return;

            _ownerHandler.RemoveStatus(StatusType.INBUBBLE);
            Explode();
        }

        private void HandleOwnerDeath(IDamageContext dmgContext)
        {
            if (_statusModule.Has(StatusType.INBUBBLE))
                HandleHit(dmgContext, 0);
        }

        private void Explode()
        {
            Explosion explosion = _injector.Instantiate(explosionPrefab).GetComponent<Explosion>();

            ExplosionContext context = new ExplosionContext(_owner, _owner.transform.position, Vector3.zero, (IAttackSource)_owner);

            explosion.SetUp(context);
        }

        private void HandleOwnerLand() => _ownerHandler.RemoveStatus(StatusType.INBUBBLE);
    }
}
