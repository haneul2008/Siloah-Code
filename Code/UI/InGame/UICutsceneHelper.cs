using Code.UI.InGame.ETC;
using Code.UI.UIStateMachine;
using EventSystem;
using UnityEngine;

namespace Code.UI.InGame
{
    public class UICutsceneHelper : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO timelineChannel;
        [SerializeField] private MainUIStateMachine stateMachine;
        [SerializeField] private BossIntro bossIntro;
        [SerializeField] private BossDefeat bossDefeat;

        private void Awake()
        {
            timelineChannel.AddListener<PlayTimelineEvent>(HandlePlayTimeline);
            timelineChannel.AddListener<EndTimelineEvent>(HandleEndTimeline);
        }

        private void OnDestroy()
        {
            timelineChannel.RemoveListener<PlayTimelineEvent>(HandlePlayTimeline);
            timelineChannel.RemoveListener<EndTimelineEvent>(HandleEndTimeline);
        }

        private void HandlePlayTimeline(PlayTimelineEvent evt)
        {
            HideUI();
        }

        private void HandleEndTimeline(EndTimelineEvent evt)
        {
            ShowUI();
        }

        public void HideUI()
        {
            stateMachine.HideCurrentUI();
        }

        public void ShowUI()
        {
            stateMachine.ShowCurrentUI();
        }

        public void ShowBossIntro()
        {
            bossIntro.Show();
        }

        public void ShowBossDefeat()
        {
            bossDefeat.Show();
        }
        
//         private void Update()
//         {
// #if UNITY_EDITOR
//             if(Keyboard.current.bKey.wasPressedThisFrame)
//                 ShowBossIntro();
//             if(Keyboard.current.uKey.wasPressedThisFrame)
//                 HideUI();
//             if(Keyboard.current.iKey.wasPressedThisFrame)
//                 ShowUI();
// #endif
//         }
    }
}