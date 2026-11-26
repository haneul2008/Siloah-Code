using Code.Modules;
using EventSystem;
using Unity.Cinemachine;
using UnityEngine;
using CustomBlend = Unity.Cinemachine.CinemachineBlenderSettings.CustomBlend;

namespace Code.Cameras
{
    public class CameraManager : MonoBehaviour
    {
        [SerializeField] private CinemachineCamOwner initCam;
        [SerializeField] private GameEventChannelSO combatChannel;
        [SerializeField] private GameEventChannelSO cameraChannel;

        private CinemachineCamOwner _currentFollowCam;
        private bool _isForceTransition;

        private void Awake()
        {
            cameraChannel.AddListener<FollowCamChangeEvent>(HandleFollowCamChanged);
            CinemachineCore.GetBlendOverride += HandleBlendOverride;
        }
        
        private void OnDestroy()
        {
            cameraChannel.RemoveListener<FollowCamChangeEvent>(HandleFollowCamChanged);
            CinemachineCore.GetBlendOverride -= HandleBlendOverride;
        }

        private CinemachineBlendDefinition HandleBlendOverride(ICinemachineCamera fromVcam, ICinemachineCamera toVcam, CinemachineBlendDefinition defaultBlend, Object owner)
        {
            if (_isForceTransition)
            {
                _isForceTransition = false;
                return new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.Cut, 0f);
            }
            
            return defaultBlend;
        }

        private void Start() => ChangeFollowCam(initCam);

        private void HandleFollowCamChanged(FollowCamChangeEvent evt) => ChangeFollowCam(evt.cam, evt.isForceTransition);

        public void ChangeFollowCamVoid(CinemachineCamOwner cam) => ChangeFollowCam(cam);
        
        public void ChangeFollowCam(CinemachineCamOwner cam, bool isForceTransition = false)
        {
            if(cam is null) return;
            
            // todo 나중에 캠 전환 로직을 넣는다면 우선순위 변경도 모듈로 분리 고려

            CinemachineCamOwner prev = _currentFollowCam;
            _currentFollowCam = cam;
            print($"Prev : {prev}, Cur : {cam}");
            TransitionCam(prev, _currentFollowCam, isForceTransition);
        }

        public void TransitionCam(CinemachineCamOwner prev, CinemachineCamOwner next, bool isForceTransition = false)
        {
            _isForceTransition = isForceTransition;
            
            if(prev != null)
               prev.Cam.Priority = 0;

            if (next != null)
            {
                next.Cam.Priority = 1;
            }
        }

        public T GetFollowCamModule<T>() where T : IModule => _currentFollowCam.GetModule<T>();
    }
}