using Code.Combat;
using Code.Combat.Attacks;
using Code.Detectors.Datas;
using UnityEngine;

namespace Code.Summons.Projectiles
{
    [CreateAssetMenu(fileName = "Projectile data", menuName = "SO/Combat/ProjectileData", order = 0)]
    public class ProjectileDataSO : BaseCombatDataSO
    {
        public LayerMask targetLayer;
        public float speed;
        public float lifeTime = 2f;
    }
}