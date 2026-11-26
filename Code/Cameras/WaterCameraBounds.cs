using Unity.Cinemachine;
using UnityEngine;

namespace Code.Cameras
{
    /// <summary>Confines one follow camera to the union of connected camera volumes.</summary>
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public sealed class WaterCameraBounds : CinemachineExtension
    {
        public BoxCollider[] BoundingVolumes;
        [Min(0f)] public float SlowingDistance = 2f;
        [Min(0.01f)] public float TransitionSmoothTime = 0.18f;

        private sealed class State : VcamExtraStateBase
        {
            public Vector3 PreviousCorrection;
            public Vector3 Velocity;
            public bool Initialized;
        }

        public Vector3 ConfinePoint(Vector3 point)
        {
            var closest = point;
            var distance = float.PositiveInfinity;
            if (BoundingVolumes == null) return point;
            foreach (var volume in BoundingVolumes)
            {
                if (volume == null || !volume.enabled || !volume.gameObject.activeInHierarchy) continue;
                var candidate = volume.ClosestPoint(point);
                var candidateDistance = (candidate - point).sqrMagnitude;
                if (candidateDistance < distance)
                {
                    closest = candidate;
                    distance = candidateDistance;
                    if (distance < 0.000001f) break;
                }
            }
            return closest;
        }

        public override float GetMaxDampTime() => TransitionSmoothTime * 1.5f;

        public override void OnTargetObjectWarped(CinemachineVirtualCameraBase vcam,
            Transform target, Vector3 positionDelta)
        {
            base.OnTargetObjectWarped(vcam, target, positionDelta);
            if (vcam.Follow == target)
            {
                var extra = GetExtraState<State>(vcam);
                extra.Initialized = false;
                extra.Velocity = Vector3.zero;
            }
        }

        protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam,
            CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
        {
            if (stage != CinemachineCore.Stage.Body) return;
            var extra = GetExtraState<State>(vcam);
            var requested = state.GetCorrectedPosition();
            var confined = ConfinePoint(requested);
            var correction = confined - requested;
            if (!extra.Initialized || !vcam.PreviousStateIsValid || deltaTime < 0f)
            {
                extra.Velocity = Vector3.zero;
            }
            else if (deltaTime > 0f)
            {
                // Smooth only the boundary correction.  Smoothing the whole camera
                // position would add a second delay on top of Cinemachine's follow.
                var smoothTime = Mathf.Max(0.01f, TransitionSmoothTime);
                var edgeCorrection = correction.magnitude;
                if (SlowingDistance > 0.001f)
                    smoothTime *= 1f + Mathf.Clamp01(edgeCorrection / SlowingDistance) * 0.5f;
                correction = Vector3.SmoothDamp(extra.PreviousCorrection, correction,
                    ref extra.Velocity, smoothTime, Mathf.Infinity, deltaTime);
            }
            else correction = extra.PreviousCorrection;
            state.PositionCorrection += correction;
            extra.PreviousCorrection = correction;
            extra.Initialized = true;
        }
    }
}
