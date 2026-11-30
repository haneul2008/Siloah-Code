using DependencyInjection.Runtime;
using System.Collections.Generic;
using Code.Detectors.Datas;
using Code.Detectors.Detections;
using UnityEngine;

namespace Code.Detectors
{
    /// <summary>
    /// DetectorSO를 사용하기 위한 연결체 컴포넌트
    /// 직접적인 세팅은 Manager, 감지는 DetectorSO가 함
    /// </summary>
    public class DetectController : MonoBehaviour
    {
        [Inject] private DetectorManager _detectorManager;

        protected virtual void Awake() { }

        private void SetDetectorTransform(DetectorDataSO detectorData)
        {
            Quaternion localRotation = Quaternion.Euler(detectorData.localRotation);

            transform.localPosition = localRotation * detectorData.localPosition;
            transform.localRotation = localRotation;    
        }

        public IEnumerable<DetectContext> Detect(DetectorDataSO detectorData)
        {
            SetDetectorTransform(detectorData);
            DetectorSO detector = _detectorManager.GetDetector(detectorData);
            return detector.Detect(transform.position, transform.rotation);
        }
        
        public bool TryRaycastClosest(DetectorDataSO rayData, out RaycastHit hit)
        {
            SetDetectorTransform(rayData);
            return Physics.Raycast(transform.position, rayData.direction, out hit,
                rayData.distance, rayData.detectLayerMask, QueryTriggerInteraction.Ignore);
        }

#if UNITY_EDITOR
        [Tooltip("오른쪽을 보고 있다는 기준(Rotation 적용 안된)"), SerializeField]
        private DetectorDataSO testDetectorData;

        [ContextMenu("TestSetDetector")]
        public void TestSetDetector()
        {
            SetDetectorTransform(testDetectorData);
        }
        
        private void OnDrawGizmosSelected()
        {
            if (!testDetectorData || UnityEditor.EditorApplication.isPlaying) return;

            Vector3 position = transform.position + testDetectorData.localPosition;

            switch (testDetectorData.detectorShapeType)
            {
                case DetectorShapeType.OverlapSphere:
                    Gizmos.color = Color.red;
                    Gizmos.DrawWireSphere(position, testDetectorData.radius);
                    break;
                case DetectorShapeType.OverlapBox:
                    Gizmos.color = Color.red;
                    Gizmos.DrawWireCube(position, testDetectorData.boxSize);
                    break;
                case DetectorShapeType.RaySphere:
                    Gizmos.color = Color.yellow;
                    Gizmos.DrawWireSphere(position, testDetectorData.radius);
                    break;
                case DetectorShapeType.RayBox:
                    Gizmos.color = Color.yellow;
                    Gizmos.DrawWireCube(position, testDetectorData.boxSize);
                    break;
                case DetectorShapeType.Ray:
                    Gizmos.color = Color.blue;
                    Gizmos.DrawRay(position, testDetectorData.direction * testDetectorData.distance);
                    break;
            }
        }
#endif
    }
}
