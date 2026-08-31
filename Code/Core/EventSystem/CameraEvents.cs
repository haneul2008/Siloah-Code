using Code.Cameras;

namespace EventSystem
{
    public static class CameraEvents
    {
        public static readonly FollowCamChangeEvent FollowCamChangeEvent = new FollowCamChangeEvent();
    }

    public class FollowCamChangeEvent : GameEvent
    {
        public CinemachineCamOwner cam;
        public bool isForceTransition;

        public FollowCamChangeEvent Initializer(CinemachineCamOwner cam, bool isForceTransition = false)
        {
            this.cam = cam;
            this.isForceTransition = isForceTransition;
            return this;
        }
    }
}