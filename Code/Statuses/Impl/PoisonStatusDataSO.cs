using UnityEngine;

namespace Code.Statuses.Impl
{
    [CreateAssetMenu(fileName = "Poison status data", menuName = "SO/Status/PoisonStatusData", order = 0)]
    public class PoisonStatusDataSO : StatusDataSO
    {
        public float nextHitTime = 1f;
        public Color burnVisualColor;
        public float colorChangeDuration;
    }
}