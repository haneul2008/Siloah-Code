using Code.Entities.Modules;

namespace Code.Enemies.Core.EnemyModules
{
    public class EnemyMovement : EntityMovement, IEnemyDataSettable
    {
        public void SetEnemyData(EnemyDataSO enemyData)
        {
            ResetAirborneKnockback();
            SetUseGravity(enemyData.isUseGravity);
            SetIsStatic(enemyData.isStatic);
            _wallBoundDistance = (enemyData.colliderData.GetHorSize() / 2f);
            InitGroundState();
        }
    }
}
