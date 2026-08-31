using DG.Tweening;
using EventSystem;
using UnityEngine;

namespace Code.Feedbacks.Managers
{
    public class CameraFeedbackManager : FeedbackManager
    {
        [SerializeField] private float minZoomValue = 10.0f;
        private float _defaultZoomValue;
        private Camera _camera;
        private Tween _cameraZoomTween;
        private float _activeZoomMagnitude;
        
        private void Awake()
        {
            if (Camera.main != null)
            {
                _camera = Camera.main;
                _defaultZoomValue = _camera.fieldOfView;
            }
            feedbackChannel.AddListener<CameraZoomFeedbackEvent>(HandleCameraZoom);
        }

        private void OnDestroy()
        {
            feedbackChannel.RemoveListener<CameraZoomFeedbackEvent>(HandleCameraZoom);
            _cameraZoomTween?.Kill(false);

            if (_camera != null)
                _camera.fieldOfView = _defaultZoomValue;
        }

        private void HandleCameraZoom(CameraZoomFeedbackEvent evt)
        {
            if (_camera == null || _camera.orthographic || evt.duration <= 0f)
                return;

            float requestedMagnitude = Mathf.Abs(evt.addZoomValue);
            if (_cameraZoomTween != null && _cameraZoomTween.IsActive() &&
                requestedMagnitude <= _activeZoomMagnitude)
                return;

            float zoomValue = Mathf.Clamp(
                _defaultZoomValue + evt.addZoomValue,
                minZoomValue,
                179f);

            if (_cameraZoomTween != null)
            {
                _cameraZoomTween.Kill(false);
            }

            _activeZoomMagnitude = requestedMagnitude;
            float halfDuration = evt.duration * 0.5f;
            _cameraZoomTween = DOTween.Sequence()
                .SetUpdate(true)
                .Append(DOTween.To(() => _camera.fieldOfView,
                    x => _camera.fieldOfView = x,
                    zoomValue,
                    halfDuration).SetEase(evt.easeType))
                .Append(DOTween.To(() => _camera.fieldOfView,
                    x => _camera.fieldOfView = x,
                    _defaultZoomValue,
                    halfDuration).SetEase(Ease.OutQuad))
                .OnComplete(ResetZoomState)
                .OnKill(() =>
                {
                    if (_cameraZoomTween == null || !_cameraZoomTween.IsActive())
                        ResetZoomState();
                });
        }

        private void ResetZoomState()
        {
            if (_camera != null)
                _camera.fieldOfView = _defaultZoomValue;

            _activeZoomMagnitude = 0f;
        }
    }
}
