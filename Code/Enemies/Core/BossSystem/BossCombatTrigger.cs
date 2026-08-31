using Code.Cameras;
using Code.Combat;
using EventSystem;
using UnityEngine;

namespace Code.Enemies.Core.BossSystem
{
    public class BossCombatTrigger : CombatTrigger
    {
        [SerializeField] private Boss boss;
        
        [SerializeField] private CinemachineCamOwner targetCam;
        [SerializeField] private GameEventChannelSO cameraChannel;
        [SerializeField] private GameEventChannelSO bossChannel;

        protected override void StartCombat()
        {
            base.StartCombat();
            var evt = BossEvents.BossStageStartEvent.Initializer(boss);
            bossChannel.RaiseEvent(evt);
        }
        
        public void EndTimeline()
        {
            bossChannel.RaiseEvent(BossEvents.BossCutSceneEndEvent);
            cameraChannel.RaiseEvent(CameraEvents.FollowCamChangeEvent.Initializer(targetCam, true));
            boss.ActiveAI();
        }
    }
}