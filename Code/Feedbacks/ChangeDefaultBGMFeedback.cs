using Ami.BroAudio;
using EventSystem;
using Feedbacks;
using UnityEngine;

namespace Code.Feedbacks
{
    public class ChangeDefaultBGMFeedback : Feedback
    {
        [SerializeField] private GameEventChannelSO feedbackChannel;
        [SerializeField] private SoundID changeID;
        [SerializeField] private bool isImmediate = true;
        
        public override void PlayFeedback()
        {
            feedbackChannel.RaiseEvent(FeedbackEvents.SetDefaultBGMEvent.Initializer(changeID, isImmediate));
        }

        public override void StopFeedback()
        {
        }
    }
}