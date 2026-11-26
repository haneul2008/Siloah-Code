using System;
using Code.Entities;
using Code.Entities.Modules;
using Code.Interactable;
using Code.Utility.Properties;
using UnityEngine;

namespace Code.Players.States
{
    [Serializable]
    public class PlayerInteractState : PlayerCanInvincibilityState
    {
        private EntityRenderer _renderer;
        private Interactor _interactor;

        public override void InitState(Entity entity, PropertyDataSO animParam)
        {
            base.InitState(entity, animParam);
            _interactor = entity.GetModule<Interactor>();
            _renderer = entity.GetModule<EntityRenderer>();

            Debug.Assert(_interactor != null, $"collector is not found: {entity.name}");
            Debug.Assert(_renderer != null, "state variable: renderer is null");
        }

        public override void Enter()
        {
            if (!_interactor.Interact(out var curInteractable))
            {
                _player.ChangeState("IDLE");
                return;
            }

            base.Enter();

            _renderer.SetFacingRight(curInteractable.Transform.position.x > _player.transform.position.x);
            _movement.SetCanManualMove(false);
            _movement.StopMovement();
            
            SetLayer(_GhostLayer);
        }

        public override void Update()
        {
            base.Update();

            if (IsAnimationComplete())
                _player.ChangeState("IDLE");
        }

        public override void Exit()
        {
            SetLayer(_PlayerLayer);
            
            _movement.SetCanManualMove(true);
            base.Exit();
        }
    }
}