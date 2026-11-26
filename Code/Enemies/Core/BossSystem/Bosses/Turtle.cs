using Code.Enemies.Core;
using Code.Enemies.Core.BossSystem;
using UnityEngine;
using UnityEngine.InputSystem;
using Feedbacks;

namespace Assets.Code.Enemies.Core.BossSystem.Bosses
{
    public class Turtle : Boss
    {
        [SerializeField] private bool jumpToAppear = true;
        [SerializeField] private FeedbackPlayer landingFeedback;

        private bool _wasAirborne;

        public override void ActiveAI()
        {
            if (jumpToAppear == false)
            {
                Renderer.gameObject.layer = LayerMask.NameToLayer("Sprite");
                SetGhostLayer(false);
                _movement.SetUseGravity(true);
                StateChannel.SendEventMessage(EnemyStateEnum.CHASE);
            }

            base.ActiveAI();
            _wasAirborne = _movement != null && !_movement.IsGrounded;
        }

        private void FixedUpdate()
        {
            if (!IsActiveAI || _movement == null)
                return;

            if (!_movement.IsGrounded)
            {
                _wasAirborne = true;
            }
            else if (_wasAirborne)
            {
                _wasAirborne = false;
                landingFeedback?.PlayFeedbacks();
            }
        }

        public override void DestroySelf()
        {
            base.DestroySelf();

            gameObject.SetActive(false);
        }

#if UNITY_EDITOR
        private void Update()
        {
            if (Keyboard.current.slashKey.wasPressedThisFrame)
                ActiveAI();
        }
#endif
    }
}
