using Code.Cameras;
using EventSystem;
using Feedbacks;
using UnityEngine;

namespace Code.Feedbacks
{
    public class CameraChangeFeedback : Feedback
    {
        [SerializeField] private GameEventChannelSO cameraChannel;
        [SerializeField] private CinemachineCamOwner targetCam;
        
        public override void PlayFeedback()
        {
            var evt = CameraEvents.FollowCamChangeEvent.Initializer(targetCam);
            cameraChannel.RaiseEvent(evt);
        }

        public override void StopFeedback()
        {
            
        }
    }
}