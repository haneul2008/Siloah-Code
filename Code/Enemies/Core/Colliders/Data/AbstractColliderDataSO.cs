using UnityEngine;

namespace Code.Enemies.Core.Colliders.Data
{
    public abstract class AbstractColliderDataSO : ScriptableObject
    {
        public ColliderType colliderType;

        public abstract float GetHorSize(); // 가로 사이즈 얻는 함수
    }
}