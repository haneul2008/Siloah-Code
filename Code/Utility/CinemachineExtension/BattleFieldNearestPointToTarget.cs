using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Splines;

namespace Code.Utility.CinemachineExtension
{
    public class BattleFieldNearestPointToTarget : SplineAutoDolly.ISplineAutoDolly
    {
        [Tooltip("스플라인 상에서 타겟과 가장 가까운 지점으로부터의 오프셋입니다.")]
        public float PositionOffset = 0;
        
        [Tooltip("플레이어가 이동하는 전체 경로의 길이입니다.")]
        public float PlayerTotalPathLength = 100f;

        public bool isPointsReverse;

        /// <summary>유효성 검사 (길이가 0이 되는 것을 방지)</summary>
        void SplineAutoDolly.ISplineAutoDolly.Validate()
        {
            PlayerTotalPathLength = Mathf.Max(PlayerTotalPathLength, 0.01f);
        }

        void SplineAutoDolly.ISplineAutoDolly.Reset() {}

        bool SplineAutoDolly.ISplineAutoDolly.RequiresTrackingTarget => true;

        /// <summary>
        /// 비율에 맞게 스플라인 상의 카메라 위치를 계산하여 반환합니다.
        /// </summary>
        float SplineAutoDolly.ISplineAutoDolly.GetSplinePosition(
            MonoBehaviour sender, Transform target, SplineContainer spline,
            float currentPosition, PathIndexUnit positionUnits, float deltaTime)
        {
            if (target == null || !spline || spline.Spline == null || spline.Splines.Count == 0)
                return currentPosition;
            
            Transform lookAtTarget = (sender as CinemachineComponentBase)?.LookAtTarget;
            if(lookAtTarget == null) 
                return currentPosition;
            
            // 1. 플레이어의 이동 비율 계산 (0.0 ~ 1.0)
            float distance = Mathf.Max(0, target.position.x - (lookAtTarget.position.x - (PlayerTotalPathLength / 2)));
            
            float ratio = distance / PlayerTotalPathLength;

            // 2. 비율 값이 0과 1 사이를 벗어나지 않도록 고정
            float normalizedPos = Mathf.Clamp01(ratio);
            normalizedPos = isPointsReverse ? 1 - normalizedPos : normalizedPos;

            // 3. 0~1 사이의 정규화된 값을 현재 스플라인의 Position 단위에 맞게 변환
            var pos = spline.Spline.ConvertIndexUnit(normalizedPos, PathIndexUnit.Normalized, positionUnits);
        
            return pos + PositionOffset;
        }
    }
}