using System.Collections.Generic;
using Code.Detectors.Datas;
using Code.Detectors.Detections;

namespace Code.Detectors
{
    public class TargetDetector : DetectController
    {
        private readonly HashSet<DetectContext> _results = new HashSet<DetectContext>();

        public bool CheckTargetDetected(DetectorDataSO detectorData, out HashSet<DetectContext> results)
        {
            _results.Clear();
            foreach (DetectContext context in Detect(detectorData))
                _results.Add(context);

            results = _results;
            return results.Count > 0;
        }
    }
}
