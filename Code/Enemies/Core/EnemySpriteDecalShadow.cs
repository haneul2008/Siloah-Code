using Code.Entities.Modules;
using UnityEngine;

namespace Code.Enemies.Core
{
    public class EnemySpriteDecalShadow : SpriteDecalShadow, IEnemyDataSettable
    {
        public void SetEnemyData(EnemyDataSO enemyData)
        {
            float size = enemyData.colliderData.GetHorSize();
            SetCurrentSize(size);
            SetDecalSize(size);
        }
    }
}