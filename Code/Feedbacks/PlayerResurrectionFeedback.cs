using Code.Combat;
using Code.Entities.FSM;
using Code.Players;
using DG.Tweening;
using UnityEngine;

namespace Feedbacks
{
    public class PlayerResurrectionFeedback : Feedback
    {
        [SerializeField] private Player player;
        [SerializeField] float resurrectionDelayTime = 2.5f;
        [SerializeField] private StateDataSO resurrectionStateData;
        [SerializeField] private int healValue = 250;

        public override void PlayFeedback()
        {
            DOVirtual.DelayedCall(resurrectionDelayTime, () =>
            {
                player.IsDead = false;
                player.GetModule<HealthModule>().AddHealth(healValue);
                player.ChangeState(resurrectionStateData.stateName);
            });
        }

        public override void StopFeedback()
        {
            
        }
    }
}