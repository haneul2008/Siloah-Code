using UnityEngine;

namespace Code.Statuses.Impl
{
    [CreateAssetMenu(fileName = "Burn status data", menuName = "SO/Status/BurnStatusData", order = 0)]
    public class BurnStatusDataSO : StatusDataSO
    {
        public float duration = 10f;
        public float nextHitTime = 1f;
        public int damage = 5;
        public Color burnVisualColor;
        public float colorChangeDuration;
    }
}