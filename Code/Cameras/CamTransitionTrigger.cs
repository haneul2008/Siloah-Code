using Code.Extensions;
using DG.Tweening;
using EventSystem;
using Input;
using UnityEngine;

namespace Code.Cameras
{
    // todo 나중에 구조 바꾸기
    public class CamTransitionTrigger : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO cameraChannel;
        [SerializeField] private CinemachineCamOwner originCam;
        [SerializeField] private CinemachineCamOwner targetCam;
        [SerializeField] private PlayerInputSO playerInput;
        
        [SerializeField] private LayerMask targetLayer;
        [SerializeField] private bool isLockInput;
        [SerializeField] private bool isRollback;
        [SerializeField] private float focusDuration;
        [SerializeField] private bool isForceTransition;

        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.IsSameLayer(targetLayer))
            {
                targetCam.Cam.Target.TrackingTarget = other.transform; 
                cameraChannel.RaiseEvent(CameraEvents.FollowCamChangeEvent.Initializer(targetCam, isForceTransition));
                if (isLockInput) playerInput.SetEnabled(false);

                if (isRollback == false)
                {
                    Release();
                    return;
                }

                DOVirtual.DelayedCall(focusDuration, HandleFocusEnd);
            }
        }

        private void HandleFocusEnd()
        {
            cameraChannel.RaiseEvent(CameraEvents.FollowCamChangeEvent.Initializer(originCam, isForceTransition));
            Release();
        }

        private void Release()
        {
            if (isLockInput) playerInput.SetEnabled(true);
            Destroy(gameObject);
        }
    }
}